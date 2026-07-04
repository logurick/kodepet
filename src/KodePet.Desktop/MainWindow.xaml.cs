using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Forms = System.Windows.Forms;
using KodePet.AI;
using KodePet.Application;
using KodePet.Domain;
using KodePet.Infrastructure;

namespace KodePet.Desktop;

public partial class MainWindow : Window
{
    private const int WsExTransparent = 0x00000020;
    private const int GwlExStyle = -20;

    private readonly SettingsStore settingsStore = new();
    private readonly IActiveWindowMonitor activeWindowMonitor = new ActiveWindowMonitor();
    private readonly IIdleTimeMonitor idleTimeMonitor = new IdleTimeMonitor();
    private readonly ContextClassifier classifier = new();
    private readonly RuleEngine ruleEngine = new();
    private readonly PetStateManager petStateManager = new();
    private readonly Forms.NotifyIcon notifyIcon;
    private readonly System.Windows.Threading.DispatcherTimer timer;
    private readonly KodePetSettings settings;
    private readonly ActivityDurationTracker tracker;
    private readonly IdleStateService idleStateService;
    private readonly PrivacyFilter privacyFilter;
    private readonly AdviceCooldown cooldown;
    private readonly HistoryRepository historyRepository;
    private readonly OllamaClient ollamaClient;
    private ActivityState previousActivityState = ActivityState.Active;
    private DateTimeOffset lastOllamaCheck = DateTimeOffset.MinValue;
    private OllamaConnectionState ollamaState = OllamaConnectionState.Disconnected;

    public MainWindow()
    {
        InitializeComponent();

        settings = settingsStore.Load();
        Left = settings.App.Left;
        Top = settings.App.Top;
        Topmost = settings.App.AlwaysOnTop;
        Opacity = settings.Pet.Opacity;

        tracker = new ActivityDurationTracker(DateTimeOffset.Now);
        idleStateService = new IdleStateService(settings.Monitoring);
        privacyFilter = new PrivacyFilter(settings.Privacy);
        cooldown = new AdviceCooldown(settings.Advice);
        historyRepository = new HistoryRepository(settingsStore.SettingsDirectory);
        ollamaClient = new OllamaClient(settings.Ollama);

        notifyIcon = CreateNotifyIcon();

        timer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(Math.Max(1, settings.Monitoring.SampleIntervalSeconds))
        };
        timer.Tick += async (_, _) => await OnTickAsync();
        timer.Start();

        Loaded += (_, _) => ApplyClickThrough(settings.App.ClickThrough);
    }

    private Forms.NotifyIcon CreateNotifyIcon()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("表示/非表示", null, (_, _) => ToggleVisibility());
        menu.Items.Add("常に手前に表示", null, (_, _) => ToggleTopmost());
        menu.Items.Add("クリック透過", null, (_, _) => ToggleClickThrough());
        menu.Items.Add("設定フォルダーを表示", null, (_, _) => ShowSpeech($"設定: {settingsStore.SettingsDirectory}"));
        menu.Items.Add("終了", null, (_, _) => ExitApplication());

        return new Forms.NotifyIcon
        {
            Text = "KodePet",
            Icon = System.Drawing.SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true
        };
    }

    private async Task OnTickAsync()
    {
        if (!settings.Monitoring.Enabled)
        {
            return;
        }

        var now = DateTimeOffset.Now;
        var idleTime = idleTimeMonitor.GetIdleTime();
        var activityState = idleStateService.GetState(idleTime);
        var rawWindow = activeWindowMonitor.GetCurrentWindow(now);
        var safeWindow = privacyFilter.Apply(rawWindow);
        var activity = tracker.Update(safeWindow, idleTime, activityState, now);
        var classification = classifier.Classify(safeWindow);
        var snapshot = new ContextSnapshot(safeWindow, activity, classification);

        UpdatePetState(activityState);

        if (previousActivityState == ActivityState.Away &&
            activityState == ActivityState.Active &&
            settings.Advice.WelcomeBackEnabled)
        {
            ShowSpeech($"おかえり。さっきは{classification.Application}で作業してたよ。");
        }

        previousActivityState = activityState;

        var candidates = ruleEngine.Evaluate(snapshot);
        AdviceDecision? decision = null;
        foreach (var candidate in candidates)
        {
            if (!cooldown.CanSpeak(candidate, now))
            {
                continue;
            }

            if (candidate.RequiresAi)
            {
                decision = await TryAskOllamaAsync(snapshot, candidates);
            }

            decision ??= new AdviceDecision(true, candidate.Message, candidate.Urgency, 1.0, candidate.Reason, candidate.RequiresVision, false);

            if (decision.ShouldSpeak && !string.IsNullOrWhiteSpace(decision.Message))
            {
                cooldown.MarkSpoken(candidate, now);
                petStateManager.Set(PetState.Speaking);
                ShowSpeech(decision.Message);
                break;
            }
        }

        historyRepository.Append(snapshot, decision);
        StateText.Text = $"{petStateManager.Current} / {classification.Category}";
    }

    private async Task<AdviceDecision?> TryAskOllamaAsync(ContextSnapshot snapshot, IReadOnlyList<AdviceCandidate> candidates)
    {
        if (DateTimeOffset.Now - lastOllamaCheck > TimeSpan.FromMinutes(2))
        {
            lastOllamaCheck = DateTimeOffset.Now;
            ollamaState = await ollamaClient.CheckConnectionAsync(CancellationToken.None);
        }

        if (ollamaState != OllamaConnectionState.Connected)
        {
            return null;
        }

        petStateManager.Set(PetState.Thinking);
        return await ollamaClient.AskAdviceAsync(snapshot, candidates, CancellationToken.None);
    }

    private void UpdatePetState(ActivityState activityState)
    {
        petStateManager.Set(activityState switch
        {
            ActivityState.Away => PetState.Sleeping,
            ActivityState.Idle => PetState.Idle,
            _ => PetState.Idle
        });
    }

    private void ShowSpeech(string message)
    {
        SpeechText.Text = message.Length > 120 ? message[..120] + "…" : message;
        SpeechBubble.Visibility = Visibility.Visible;
    }

    private void OnCloseSpeechClick(object sender, RoutedEventArgs e)
    {
        SpeechBubble.Visibility = Visibility.Collapsed;
        petStateManager.Set(PetState.Idle);
    }

    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void ToggleVisibility()
    {
        Visibility = Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
    }

    private void ToggleTopmost()
    {
        Topmost = !Topmost;
        settings.App.AlwaysOnTop = Topmost;
        settingsStore.Save(settings);
    }

    private void ToggleClickThrough()
    {
        settings.App.ClickThrough = !settings.App.ClickThrough;
        ApplyClickThrough(settings.App.ClickThrough);
        settingsStore.Save(settings);
    }

    private void ApplyClickThrough(bool enabled)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var style = GetWindowLong(hwnd, GwlExStyle);
        SetWindowLong(hwnd, GwlExStyle, enabled ? style | WsExTransparent : style & ~WsExTransparent);
    }

    private void ExitApplication()
    {
        notifyIcon.Visible = false;
        notifyIcon.Dispose();
        System.Windows.Application.Current.Shutdown();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        settings.App.Left = Left;
        settings.App.Top = Top;
        settingsStore.Save(settings);
        notifyIcon.Visible = false;
        notifyIcon.Dispose();
        base.OnClosing(e);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int GetWindowLong(nint hWnd, int nIndex);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);
}
