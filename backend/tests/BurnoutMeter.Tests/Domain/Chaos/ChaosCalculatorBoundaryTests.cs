using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosCalculatorBoundaryTests
{
    [Fact]
    public void CalculateReturnsExpectedSanityCheckResult()
    {
        var calculator = new ChaosCalculator(ChaosScoringPolicy.Default);
        var input = CreateInput(
            sleepMinutes: 360,
            quality: 3,
            workMinutes: 480,
            commuteMinutes: 90,
            commitmentMinutes: 60,
            desiredMinutes: 120);

        var result = CalculateAndAssertContributions(calculator, input);

        Assert.Equal(50m, result.Factors[0].Score);
        Assert.Equal(62.5m, result.Factors[1].Score);
        Assert.Equal(20m, result.Factors[2].Score);
        Assert.True(Math.Abs(result.Factors[3].Score - 14.2857m) < 0.0001m);
        Assert.Equal(210, result.FreeMinutes);
        Assert.Equal(42, result.Index);
        Assert.Equal(ChaosBand.Manageable, result.Band);
        Assert.Equal(ChaosFactor.Sleep, result.Factors[0].Factor);
        Assert.Equal(ChaosFactor.Workload, result.Factors[1].Factor);
        Assert.Equal(ChaosFactor.Commitments, result.Factors[2].Factor);
        Assert.Equal(ChaosFactor.TimePressure, result.Factors[3].Factor);
    }

    [Fact]
    public void CalculateIsDeterministicForSameInput()
    {
        var calculator = new ChaosCalculator(ChaosScoringPolicy.Default);
        var input = CreateInput(
            sleepMinutes: 360,
            quality: 3,
            workMinutes: 480,
            commuteMinutes: 90,
            commitmentMinutes: 60,
            desiredMinutes: 120);

        var firstResult = CalculateAndAssertContributions(calculator, input);
        var secondResult = CalculateAndAssertContributions(calculator, input);

        Assert.Equal(firstResult.Index, secondResult.Index);
        Assert.Equal(firstResult.Band, secondResult.Band);
        Assert.Equal(firstResult.FreeMinutes, secondResult.FreeMinutes);
        Assert.Equal(firstResult.Factors.Count, secondResult.Factors.Count);
        for (var index = 0; index < firstResult.Factors.Count; index++)
        {
            Assert.Equal(firstResult.Factors[index].Factor, secondResult.Factors[index].Factor);
            Assert.Equal(firstResult.Factors[index].Score, secondResult.Factors[index].Score);
            Assert.Equal(firstResult.Factors[index].Weight, secondResult.Factors[index].Weight);
            Assert.Equal(firstResult.Factors[index].Contribution, secondResult.Factors[index].Contribution);
        }
    }

    [Theory]
    [InlineData(480, 5, 0)]
    [InlineData(240, 1, 100)]
    [InlineData(481, 5, 0)]
    [InlineData(239, 1, 100)]
    [InlineData(360, 5, 40)]
    [InlineData(480, 1, 20)]
    public void CalculateScoresSleepWithinAndBeyondCurveLimits(
        int sleepMinutes,
        int quality,
        decimal expectedScore)
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(sleepMinutes: sleepMinutes, quality: quality));

        Assert.Equal(expectedScore, result.Factors[0].Score);
    }

    [Theory]
    [InlineData(240, 0, 0)]
    [InlineData(840, 0, 100)]
    [InlineData(0, 560, 100)]
    [InlineData(0, 160, 0)]
    [InlineData(900, 0, 100)]
    public void CalculateScoresWorkloadWithinAndBeyondCurveLimits(
        int workMinutes,
        int commuteMinutes,
        decimal expectedScore)
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(workMinutes: workMinutes, commuteMinutes: commuteMinutes));

        Assert.Equal(expectedScore, result.Factors[1].Score);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(150, 50)]
    [InlineData(300, 100)]
    [InlineData(400, 100)]
    public void CalculateScoresCommitmentsWithinAndBeyondCurveLimits(
        int commitmentMinutes,
        decimal expectedScore)
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(commitmentMinutes: commitmentMinutes));

        Assert.Equal(expectedScore, result.Factors[2].Score);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 840, 0)]
    [InlineData(120, 840, 100)]
    [InlineData(420, 0, 0)]
    [InlineData(840, 0, 100)]
    [InlineData(1680, 0, 100)]
    [InlineData(630, 0, 50)]
    public void CalculateScoresTimePressureFromDesiredToFreeTimeRatio(
        int desiredMinutes,
        int workMinutes,
        decimal expectedScore)
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(workMinutes: workMinutes, desiredMinutes: desiredMinutes));

        Assert.Equal(expectedScore, result.Factors[3].Score);
    }

    [Fact]
    public void CalculateAcceptsDayTotalOfExactlyOneDay()
    {
        var input = CreateInput(
            sleepMinutes: 480,
            workMinutes: 480,
            commuteMinutes: 240,
            commitmentMinutes: 240);

        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            input);

        Assert.Equal(0, result.FreeMinutes);
    }

    [Fact]
    public void ChaosInputRejectsDayTotalAboveOneDay()
    {
        Assert.Throws<DomainValidationException>(() => CreateInput(
            sleepMinutes: 480,
            workMinutes: 481,
            commuteMinutes: 240,
            commitmentMinutes: 240));
    }

    [Fact]
    public void CalculateReturnsCalmForBestCase()
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(sleepMinutes: 480, quality: 5));

        Assert.Equal(0, result.Index);
        Assert.Equal(ChaosBand.Calm, result.Band);
    }

    [Fact]
    public void CalculateReturnsSurvivalForWorstCase()
    {
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(ChaosScoringPolicy.Default),
            CreateInput(
                sleepMinutes: 240,
                quality: 1,
                workMinutes: 840,
                commitmentMinutes: 300,
                desiredMinutes: 120));

        Assert.Equal(100, result.Index);
        Assert.Equal(ChaosBand.Survival, result.Band);
    }

    [Fact]
    public void CalculateRoundsMidpointsAwayFromZero()
    {
        var policy = new ChaosScoringPolicy(
            new ChaosWeights(0m, 1m, 0m, 0m),
            ChaosScoringPolicy.Default.Bands);
        var result = CalculateAndAssertContributions(
            new ChaosCalculator(policy),
            CreateInput(
                sleepMinutes: 480,
                quality: 5,
                workMinutes: 480,
                commuteMinutes: 90));

        Assert.Equal(62.5m, result.Factors[1].Score);
        Assert.Equal(63, result.Index);
    }

    [Fact]
    public void CalculatorAndCalculateRejectNullArguments()
    {
        Assert.Throws<DomainValidationException>(() => new ChaosCalculator(null!));

        var calculator = new ChaosCalculator(ChaosScoringPolicy.Default);
        Assert.Throws<DomainValidationException>(() => calculator.Calculate(null!));
    }

    private static ChaosResult CalculateAndAssertContributions(
        ChaosCalculator calculator,
        ChaosInput input)
    {
        var result = calculator.Calculate(input);

        foreach (var factor in result.Factors)
        {
            Assert.Equal(factor.Score * factor.Weight, factor.Contribution);
        }

        return result;
    }

    private static ChaosInput CreateInput(
        int sleepMinutes = 480,
        int quality = 5,
        int workMinutes = 0,
        int commuteMinutes = 0,
        int commitmentMinutes = 0,
        int desiredMinutes = 0)
    {
        var commitments = commitmentMinutes == 0
            ? Array.Empty<FixedCommitment>()
            : [new FixedCommitment("Commitment", commitmentMinutes)];
        var desiredBlocks = CreateDesiredBlocks(desiredMinutes);

        return new ChaosInput(
            new SleepInput(sleepMinutes, quality),
            new WorkloadInput(workMinutes, commuteMinutes),
            commitments,
            desiredBlocks);
    }

    private static List<DesiredBlock> CreateDesiredBlocks(int desiredMinutes)
    {
        var desiredBlocks = new List<DesiredBlock>();
        while (desiredMinutes > 0)
        {
            var durationMinutes = Math.Min(desiredMinutes, ChaosLimits.MinutesPerDay);
            desiredBlocks.Add(new DesiredBlock(DesiredBlockKind.Study, durationMinutes));
            desiredMinutes -= durationMinutes;
        }

        return desiredBlocks;
    }
}
