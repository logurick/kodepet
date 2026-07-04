namespace KodePet.Domain;

public enum ActivityState
{
    Active,
    Idle,
    Away
}

public enum PetState
{
    Idle,
    Thinking,
    Speaking,
    Working,
    Warning,
    Sleeping,
    Error
}

public sealed record WindowContext(
    nint Hwnd,
    int ProcessId,
    string ProcessName,
    string? ExecutablePath,
    string? WindowTitle,
    DateTimeOffset StartedAt,
    TimeSpan Duration,
    bool IsSensitive = false)
{
    public WindowContext Redact() =>
        this with
        {
            WindowTitle = null,
            ExecutablePath = null,
            IsSensitive = true
        };
}

public sealed record ActivitySnapshot(
    TimeSpan ContinuousActivity,
    TimeSpan SameApplication,
    TimeSpan SameWindow,
    int WindowSwitchCountTotal,
    int WindowSwitchCountLast10Minutes,
    TimeSpan IdleTime,
    ActivityState ActivityState);

public sealed record ContextClassification(
    string Category,
    string Application,
    double Confidence);

public sealed record AdviceDecision(
    bool ShouldSpeak,
    string? Message,
    string Urgency,
    double Confidence,
    string Reason,
    bool RequiresVision,
    bool RequiresCodex);

public sealed record AdviceCandidate(
    string Reason,
    string Message,
    string Urgency,
    bool RequiresAi = false,
    bool RequiresVision = false);

public sealed record ContextSnapshot(
    WindowContext Window,
    ActivitySnapshot Activity,
    ContextClassification Classification);
