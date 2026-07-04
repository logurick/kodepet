using KodePet.Domain;

namespace KodePet.Application;

public sealed class IdleStateService
{
    private readonly MonitoringSettings settings;

    public IdleStateService(MonitoringSettings settings)
    {
        this.settings = settings;
    }

    public ActivityState GetState(TimeSpan idleTime)
    {
        if (idleTime.TotalSeconds >= settings.AwayThresholdSeconds)
        {
            return ActivityState.Away;
        }

        if (idleTime.TotalSeconds >= settings.IdleThresholdSeconds)
        {
            return ActivityState.Idle;
        }

        return ActivityState.Active;
    }
}
