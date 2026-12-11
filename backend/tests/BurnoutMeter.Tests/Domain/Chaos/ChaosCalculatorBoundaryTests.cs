using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosCalculatorBoundaryTests
{
    [Fact]
    public void CalculateReturnsExpectedSanityCheckResult()
    {
        var calculator = new ChaosCalculator(ChaosScoringPolicy.Default);
        var input = CreateInput();

        var result = calculator.Calculate(input);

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
        var input = CreateInput();

        var firstResult = calculator.Calculate(input);
        var secondResult = calculator.Calculate(input);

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

    [Fact]
    public void CalculatorAndCalculateRejectNullArguments()
    {
        Assert.Throws<DomainValidationException>(() => new ChaosCalculator(null!));

        var calculator = new ChaosCalculator(ChaosScoringPolicy.Default);
        Assert.Throws<DomainValidationException>(() => calculator.Calculate(null!));
    }

    private static ChaosInput CreateInput() =>
        new(
            new SleepInput(360, 3),
            new WorkloadInput(480, 90),
            [new FixedCommitment("Appointment", 60)],
            [new DesiredBlock(DesiredBlockKind.Study, 120)]);
}
