using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class ScheduleSummary
{
    public ScheduleSummary(
        int scheduledMinutes,
        int unscheduledMinutes,
        int remainingFreeMinutes,
        int longestFreeWindowMinutes)
    {
        EnsureValidMinutes(scheduledMinutes, nameof(scheduledMinutes));
        EnsureValidMinutes(unscheduledMinutes, nameof(unscheduledMinutes));
        EnsureValidMinutes(remainingFreeMinutes, nameof(remainingFreeMinutes));
        EnsureValidMinutes(longestFreeWindowMinutes, nameof(longestFreeWindowMinutes));

        ScheduledMinutes = scheduledMinutes;
        UnscheduledMinutes = unscheduledMinutes;
        RemainingFreeMinutes = remainingFreeMinutes;
        LongestFreeWindowMinutes = longestFreeWindowMinutes;
    }

    public int ScheduledMinutes { get; }

    public int UnscheduledMinutes { get; }

    public int RemainingFreeMinutes { get; }

    public int LongestFreeWindowMinutes { get; }

    private static void EnsureValidMinutes(int minutes, string parameterName)
    {
        if (minutes is < 0 or > SchedulingLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"O valor de {parameterName} deve estar entre 0 e {SchedulingLimits.MinutesPerDay} minutos.");
        }
    }
}
