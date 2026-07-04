using KodePet.Domain;

namespace KodePet.Application;

public sealed class AdviceCooldown
{
    private readonly AdviceSettings settings;
    private readonly List<(DateTimeOffset At, string Reason, string Message)> spoken = new();

    public AdviceCooldown(AdviceSettings settings)
    {
        this.settings = settings;
    }

    public bool CanSpeak(AdviceCandidate candidate, DateTimeOffset now)
    {
        if (!settings.Enabled || settings.FocusMode || settings.QuietMode)
        {
            return false;
        }

        spoken.RemoveAll(item => now - item.At > TimeSpan.FromHours(1));

        if (spoken.Count >= settings.MaxMessagesPerHour)
        {
            return false;
        }

        var latest = spoken.OrderByDescending(item => item.At).FirstOrDefault();
        if (latest.At != default && now - latest.At < TimeSpan.FromMinutes(settings.GlobalCooldownMinutes))
        {
            return false;
        }

        if (spoken.Any(item => item.Reason == candidate.Reason &&
                               now - item.At < TimeSpan.FromMinutes(settings.SameReasonCooldownMinutes)))
        {
            return false;
        }

        if (spoken.Any(item => item.Message == candidate.Message &&
                               now - item.At < TimeSpan.FromMinutes(settings.SameReasonCooldownMinutes)))
        {
            return false;
        }

        return true;
    }

    public void MarkSpoken(AdviceCandidate candidate, DateTimeOffset now)
    {
        spoken.Add((now, candidate.Reason, candidate.Message));
    }
}
