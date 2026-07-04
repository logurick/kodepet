using KodePet.Domain;

namespace KodePet.Application;

public sealed class ActivityDurationTracker
{
    private readonly Queue<DateTimeOffset> switchTimes = new();
    private DateTimeOffset continuousStartedAt;
    private DateTimeOffset sameApplicationStartedAt;
    private DateTimeOffset sameWindowStartedAt;
    private string? currentProcess;
    private string? currentTitle;
    private int totalSwitches;

    public ActivityDurationTracker(DateTimeOffset startedAt)
    {
        continuousStartedAt = startedAt;
        sameApplicationStartedAt = startedAt;
        sameWindowStartedAt = startedAt;
    }

    public ActivitySnapshot Update(WindowContext context, TimeSpan idleTime, ActivityState state, DateTimeOffset now)
    {
        if (state is ActivityState.Idle or ActivityState.Away)
        {
            continuousStartedAt = now;
        }

        if (!StringComparer.OrdinalIgnoreCase.Equals(currentProcess, context.ProcessName))
        {
            currentProcess = context.ProcessName;
            sameApplicationStartedAt = now;
            RegisterSwitch(now);
        }

        if (!StringComparer.Ordinal.Equals(currentTitle, context.WindowTitle))
        {
            currentTitle = context.WindowTitle;
            sameWindowStartedAt = now;
            RegisterSwitch(now);
        }

        PruneSwitches(now);

        return new ActivitySnapshot(
            now - continuousStartedAt,
            now - sameApplicationStartedAt,
            now - sameWindowStartedAt,
            totalSwitches,
            switchTimes.Count,
            idleTime,
            state);
    }

    private void RegisterSwitch(DateTimeOffset now)
    {
        totalSwitches++;
        switchTimes.Enqueue(now);
    }

    private void PruneSwitches(DateTimeOffset now)
    {
        while (switchTimes.Count > 0 && now - switchTimes.Peek() > TimeSpan.FromMinutes(10))
        {
            switchTimes.Dequeue();
        }
    }
}
