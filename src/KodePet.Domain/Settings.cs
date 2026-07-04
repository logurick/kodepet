namespace KodePet.Domain;

public sealed class KodePetSettings
{
    public AppSettings App { get; init; } = new();
    public PetSettings Pet { get; init; } = new();
    public MonitoringSettings Monitoring { get; init; } = new();
    public AdviceSettings Advice { get; init; } = new();
    public OllamaSettings Ollama { get; init; } = new();
    public PrivacySettings Privacy { get; init; } = new();
    public HistorySettings History { get; init; } = new();
}

public sealed class AppSettings
{
    public bool StartWithWindows { get; init; }
    public bool AlwaysOnTop { get; set; } = true;
    public bool ClickThrough { get; set; }
    public double Left { get; set; } = 120;
    public double Top { get; set; } = 120;
}

public sealed class PetSettings
{
    public double Scale { get; init; } = 1.0;
    public double Opacity { get; init; } = 1.0;
}

public sealed class MonitoringSettings
{
    public bool Enabled { get; init; } = true;
    public int SampleIntervalSeconds { get; init; } = 5;
    public int IdleThresholdSeconds { get; init; } = 300;
    public int AwayThresholdSeconds { get; init; } = 900;
}

public sealed class AdviceSettings
{
    public bool Enabled { get; init; } = true;
    public int GlobalCooldownMinutes { get; init; } = 10;
    public int SameReasonCooldownMinutes { get; init; } = 30;
    public int MaxMessagesPerHour { get; init; } = 4;
    public bool FocusMode { get; set; }
    public bool QuietMode { get; set; }
    public bool WelcomeBackEnabled { get; init; } = true;
}

public sealed class OllamaSettings
{
    public bool Enabled { get; init; } = true;
    public string BaseUrl { get; init; } = "http://localhost:11434";
    public string Model { get; init; } = "";
    public int TimeoutSeconds { get; init; } = 30;
}

public sealed class PrivacySettings
{
    public string[] DenyProcessNames { get; init; } =
    [
        "Bitwarden.exe",
        "KeePass.exe",
        "KeePassXC.exe",
        "1Password.exe",
        "mstsc.exe",
        "CredentialUIBroker.exe"
    ];

    public string[] SensitiveTitlePatterns { get; init; } =
    [
        "password",
        "パスワード",
        "認証",
        "credential",
        "secret",
        "token"
    ];
}

public sealed class HistorySettings
{
    public int RetentionDays { get; init; } = 7;
}
