using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosScoringPolicy
{
    public ChaosScoringPolicy(
        ChaosWeights weights,
        ChaosBandThresholds bands,
        int referenceSleepMinutes = 480,
        int dailyReserveMinutes = 120,
        int sleepFullScoreMinutes = 480,
        int sleepZeroScoreMinutes = 240,
        decimal sleepDurationShare = 0.8m,
        decimal sleepQualityShare = 0.2m,
        decimal commuteMultiplier = 1.5m,
        int workloadLowMinutes = 240,
        int workloadHighMinutes = 840,
        int commitmentsHighMinutes = 300,
        decimal pressureLowRatio = 0.5m,
        decimal pressureHighRatio = 1.0m)
    {
        Weights = weights ?? throw new DomainValidationException("Chaos weights are required.");
        Bands = bands ?? throw new DomainValidationException("Chaos band thresholds are required.");

        if (referenceSleepMinutes < 0)
        {
            throw new DomainValidationException("Reference sleep minutes cannot be negative.");
        }

        if (dailyReserveMinutes < 0)
        {
            throw new DomainValidationException("Daily reserve minutes cannot be negative.");
        }

        if ((decimal)referenceSleepMinutes + dailyReserveMinutes > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"Reference sleep and daily reserve minutes cannot exceed {ChaosLimits.MinutesPerDay}.");
        }

        if (sleepFullScoreMinutes < 0)
        {
            throw new DomainValidationException("Sleep full-score minutes cannot be negative.");
        }

        if (sleepZeroScoreMinutes < 0)
        {
            throw new DomainValidationException("Sleep zero-score minutes cannot be negative.");
        }

        if (sleepFullScoreMinutes <= sleepZeroScoreMinutes)
        {
            throw new DomainValidationException(
                "Sleep full-score minutes must be greater than sleep zero-score minutes.");
        }

        if (sleepDurationShare < 0)
        {
            throw new DomainValidationException("Sleep duration share cannot be negative.");
        }

        if (sleepQualityShare < 0)
        {
            throw new DomainValidationException("Sleep quality share cannot be negative.");
        }

        if (sleepDurationShare + sleepQualityShare != 1m)
        {
            throw new DomainValidationException("Sleep duration and quality shares must sum exactly to 1.");
        }

        if (commuteMultiplier < 0)
        {
            throw new DomainValidationException("Commute multiplier cannot be negative.");
        }

        if (workloadLowMinutes < 0)
        {
            throw new DomainValidationException("Workload low minutes cannot be negative.");
        }

        if (workloadHighMinutes < 0)
        {
            throw new DomainValidationException("Workload high minutes cannot be negative.");
        }

        if (workloadLowMinutes >= workloadHighMinutes)
        {
            throw new DomainValidationException("Workload low minutes must be less than workload high minutes.");
        }

        if (commitmentsHighMinutes <= 0)
        {
            throw new DomainValidationException("Commitments high minutes must be greater than zero.");
        }

        if (pressureLowRatio < 0)
        {
            throw new DomainValidationException("Pressure low ratio cannot be negative.");
        }

        if (pressureHighRatio < 0)
        {
            throw new DomainValidationException("Pressure high ratio cannot be negative.");
        }

        if (pressureLowRatio >= pressureHighRatio)
        {
            throw new DomainValidationException("Pressure low ratio must be less than pressure high ratio.");
        }

        ReferenceSleepMinutes = referenceSleepMinutes;
        DailyReserveMinutes = dailyReserveMinutes;
        SleepFullScoreMinutes = sleepFullScoreMinutes;
        SleepZeroScoreMinutes = sleepZeroScoreMinutes;
        SleepDurationShare = sleepDurationShare;
        SleepQualityShare = sleepQualityShare;
        CommuteMultiplier = commuteMultiplier;
        WorkloadLowMinutes = workloadLowMinutes;
        WorkloadHighMinutes = workloadHighMinutes;
        CommitmentsHighMinutes = commitmentsHighMinutes;
        PressureLowRatio = pressureLowRatio;
        PressureHighRatio = pressureHighRatio;
    }

    public static ChaosScoringPolicy Default { get; } = new(
        new ChaosWeights(0.35m, 0.30m, 0.15m, 0.20m),
        new ChaosBandThresholds(25, 50, 70, 85));

    public ChaosWeights Weights { get; }

    public ChaosBandThresholds Bands { get; }

    public int ReferenceSleepMinutes { get; }

    public int DailyReserveMinutes { get; }

    public int SleepFullScoreMinutes { get; }

    public int SleepZeroScoreMinutes { get; }

    public decimal SleepDurationShare { get; }

    public decimal SleepQualityShare { get; }

    public decimal CommuteMultiplier { get; }

    public int WorkloadLowMinutes { get; }

    public int WorkloadHighMinutes { get; }

    public int CommitmentsHighMinutes { get; }

    public decimal PressureLowRatio { get; }

    public decimal PressureHighRatio { get; }
}
