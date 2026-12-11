using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosScoringPolicyTests
{
    [Fact]
    public void DefaultPolicyHasExpectedValues()
    {
        var policy = ChaosScoringPolicy.Default;

        Assert.Equal(0.35m, policy.Weights.Sleep);
        Assert.Equal(0.30m, policy.Weights.Workload);
        Assert.Equal(0.15m, policy.Weights.Commitments);
        Assert.Equal(0.20m, policy.Weights.TimePressure);
        Assert.Equal(25, policy.Bands.ManageableFrom);
        Assert.Equal(50, policy.Bands.ChaoticFrom);
        Assert.Equal(70, policy.Bands.CriticalFrom);
        Assert.Equal(85, policy.Bands.SurvivalFrom);
        Assert.Equal(480, policy.ReferenceSleepMinutes);
        Assert.Equal(120, policy.DailyReserveMinutes);
        Assert.Equal(480, policy.SleepFullScoreMinutes);
        Assert.Equal(240, policy.SleepZeroScoreMinutes);
        Assert.Equal(0.8m, policy.SleepDurationShare);
        Assert.Equal(0.2m, policy.SleepQualityShare);
        Assert.Equal(1.5m, policy.CommuteMultiplier);
        Assert.Equal(240, policy.WorkloadLowMinutes);
        Assert.Equal(840, policy.WorkloadHighMinutes);
        Assert.Equal(300, policy.CommitmentsHighMinutes);
        Assert.Equal(0.5m, policy.PressureLowRatio);
        Assert.Equal(1.0m, policy.PressureHighRatio);
    }

    [Theory]
    [InlineData(0.29)]
    [InlineData(0.31)]
    public void ChaosWeightsRejectsSumNotEqualToOne(decimal workloadWeight)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosWeights(0.35m, workloadWeight, 0.15m, 0.20m));
    }

    [Theory]
    [InlineData(-0.01, 0.31, 0.30, 0.40)]
    [InlineData(0.35, -0.01, 0.16, 0.50)]
    [InlineData(0.35, 0.30, -0.01, 0.36)]
    [InlineData(0.35, 0.30, 0.15, -0.01)]
    public void ChaosWeightsRejectsNegativeWeights(
        decimal sleep,
        decimal workload,
        decimal commitments,
        decimal timePressure)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosWeights(sleep, workload, commitments, timePressure));
    }

    [Fact]
    public void ChaosWeightsRejectsWeightAboveOne()
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosWeights(1.01m, 0, 0, 0));
    }

    [Theory]
    [InlineData(25, 25, 70, 85)]
    [InlineData(25, 50, 50, 85)]
    [InlineData(25, 50, 70, 70)]
    [InlineData(50, 40, 70, 85)]
    public void ChaosBandThresholdsRejectsEqualOrDecreasingValues(
        int manageableFrom,
        int chaoticFrom,
        int criticalFrom,
        int survivalFrom)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosBandThresholds(manageableFrom, chaoticFrom, criticalFrom, survivalFrom));
    }

    [Theory]
    [InlineData(0, 25, 50, 85)]
    [InlineData(25, 50, 70, 101)]
    public void ChaosBandThresholdsRejectsValuesOutsideRange(
        int manageableFrom,
        int chaoticFrom,
        int criticalFrom,
        int survivalFrom)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosBandThresholds(manageableFrom, chaoticFrom, criticalFrom, survivalFrom));
    }

    [Theory]
    [InlineData(240, 240, 840, 300, 0.5, 1.0)]
    [InlineData(480, 480, 480, 300, 0.5, 1.0)]
    [InlineData(500, 480, 450, 300, 0.5, 1.0)]
    [InlineData(240, 480, 840, 0, 0.5, 1.0)]
    [InlineData(240, 480, 840, 300, 1.0, 1.0)]
    [InlineData(240, 480, 840, 300, 1.1, 1.0)]
    public void PolicyRejectsCurvesWithLowGreaterThanOrEqualToHigh(
        int workloadLowMinutes,
        int sleepFullScoreMinutes,
        int workloadHighMinutes,
        int commitmentsHighMinutes,
        decimal pressureLowRatio,
        decimal pressureHighRatio)
    {
        Assert.Throws<DomainValidationException>(() => new ChaosScoringPolicy(
            CreateWeights(),
            CreateBands(),
            sleepFullScoreMinutes: sleepFullScoreMinutes,
            sleepZeroScoreMinutes: 240,
            workloadLowMinutes: workloadLowMinutes,
            workloadHighMinutes: workloadHighMinutes,
            commitmentsHighMinutes: commitmentsHighMinutes,
            pressureLowRatio: pressureLowRatio,
            pressureHighRatio: pressureHighRatio));
    }

    [Fact]
    public void CustomPolicyCanBeConstructedWithValidValues()
    {
        var weights = new ChaosWeights(0.4m, 0.3m, 0.2m, 0.1m);
        var bands = new ChaosBandThresholds(20, 45, 65, 90);

        var policy = new ChaosScoringPolicy(
            weights,
            bands,
            referenceSleepMinutes: 450,
            dailyReserveMinutes: 100,
            sleepFullScoreMinutes: 500,
            sleepZeroScoreMinutes: 200,
            sleepDurationShare: 0.7m,
            sleepQualityShare: 0.3m,
            commuteMultiplier: 1.2m,
            workloadLowMinutes: 200,
            workloadHighMinutes: 900,
            commitmentsHighMinutes: 360,
            pressureLowRatio: 0.4m,
            pressureHighRatio: 1.2m);

        Assert.Same(weights, policy.Weights);
        Assert.Same(bands, policy.Bands);
        Assert.Equal(450, policy.ReferenceSleepMinutes);
        Assert.Equal(100, policy.DailyReserveMinutes);
        Assert.Equal(500, policy.SleepFullScoreMinutes);
        Assert.Equal(200, policy.SleepZeroScoreMinutes);
        Assert.Equal(0.7m, policy.SleepDurationShare);
        Assert.Equal(0.3m, policy.SleepQualityShare);
        Assert.Equal(1.2m, policy.CommuteMultiplier);
        Assert.Equal(200, policy.WorkloadLowMinutes);
        Assert.Equal(900, policy.WorkloadHighMinutes);
        Assert.Equal(360, policy.CommitmentsHighMinutes);
        Assert.Equal(0.4m, policy.PressureLowRatio);
        Assert.Equal(1.2m, policy.PressureHighRatio);
    }

    [Fact]
    public void PolicyRejectsNegativeValuesAndInvalidDailyAllocation()
    {
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), referenceSleepMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), dailyReserveMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), referenceSleepMinutes: 1321));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), sleepFullScoreMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), sleepZeroScoreMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), sleepDurationShare: -0.1m, sleepQualityShare: 1.1m));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), commuteMultiplier: -0.1m));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), workloadLowMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), workloadHighMinutes: -1));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), CreateBands(), pressureLowRatio: -0.1m, pressureHighRatio: 1.1m));
    }

    [Fact]
    public void PolicyRejectsNullWeightsAndBands()
    {
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(null!, CreateBands()));
        Assert.Throws<DomainValidationException>(() =>
            new ChaosScoringPolicy(CreateWeights(), null!));
    }

    private static ChaosWeights CreateWeights() => new(0.35m, 0.30m, 0.15m, 0.20m);

    private static ChaosBandThresholds CreateBands() => new(25, 50, 70, 85);
}
