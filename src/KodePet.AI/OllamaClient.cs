using System.Net.Http.Json;
using System.Text.Json;
using KodePet.Domain;

namespace KodePet.AI;

public enum OllamaConnectionState
{
    Connected,
    Disconnected,
    Checking,
    Error
}

public sealed class OllamaClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient httpClient;
    private readonly OllamaSettings settings;

    public OllamaClient(OllamaSettings settings, HttpClient? httpClient = null)
    {
        this.settings = settings;
        this.httpClient = httpClient ?? new HttpClient
        {
            BaseAddress = new Uri(settings.BaseUrl),
            Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds)
        };
    }

    public async Task<OllamaConnectionState> CheckConnectionAsync(CancellationToken cancellationToken)
    {
        if (!settings.Enabled)
        {
            return OllamaConnectionState.Disconnected;
        }

        try
        {
            using var response = await httpClient.GetAsync("/api/tags", cancellationToken);
            return response.IsSuccessStatusCode ? OllamaConnectionState.Connected : OllamaConnectionState.Error;
        }
        catch (OperationCanceledException)
        {
            return OllamaConnectionState.Error;
        }
        catch
        {
            return OllamaConnectionState.Disconnected;
        }
    }

    public async Task<AdviceDecision?> AskAdviceAsync(
        ContextSnapshot snapshot,
        IReadOnlyList<AdviceCandidate> signals,
        CancellationToken cancellationToken)
    {
        if (!settings.Enabled || string.IsNullOrWhiteSpace(settings.Model))
        {
            return null;
        }

        var request = new
        {
            model = settings.Model,
            stream = false,
            prompt = BuildPrompt(snapshot, signals),
            format = "json"
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync("/api/generate", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(JsonOptions, cancellationToken);
            if (string.IsNullOrWhiteSpace(payload?.Response))
            {
                return null;
            }

            return JsonSerializer.Deserialize<AdviceDecision>(payload.Response, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static string BuildPrompt(ContextSnapshot snapshot, IReadOnlyList<AdviceCandidate> signals)
    {
        var input = new
        {
            current = new
            {
                process = snapshot.Window.ProcessName,
                windowTitle = snapshot.Window.IsSensitive ? null : snapshot.Window.WindowTitle,
                durationSeconds = (int)snapshot.Window.Duration.TotalSeconds
            },
            activity = new
            {
                continuousMinutes = (int)snapshot.Activity.ContinuousActivity.TotalMinutes,
                idleSeconds = (int)snapshot.Activity.IdleTime.TotalSeconds,
                switchCount10m = snapshot.Activity.WindowSwitchCountLast10Minutes
            },
            context = new
            {
                snapshot.Classification.Category
            },
            signals = signals.Select(signal => signal.Reason).ToArray()
        };

        return """
        あなたはWindowsデスクトップ上に常駐するAIペット「KodePet」です。
        基本は発言せず、明確な理由がある場合だけ短く助言してください。
        説教、過剰推測、機密情報の要求、危険な操作の提案は禁止です。
        JSONのみを返してください。
        形式: {"shouldSpeak":true,"message":"短い日本語","urgency":"low","confidence":0.8,"reason":"reason","requiresVision":false,"requiresCodex":false}

        入力:
        """ + JsonSerializer.Serialize(input, JsonOptions);
    }

    private sealed record OllamaGenerateResponse(string? Response);
}
