namespace BurnoutMeter.Domain.Scheduling;

public static class SchedulingLimits
{
    public const int MinutesPerDay = 1440;
    public const int MinAwakeMinutes = 60;
    public const int MaxBlocks = 10;
    public const int MaxBusyIntervals = 30;
    public const int MaxIdLength = 40;
    public const int MaxLabelLength = 80;
}
