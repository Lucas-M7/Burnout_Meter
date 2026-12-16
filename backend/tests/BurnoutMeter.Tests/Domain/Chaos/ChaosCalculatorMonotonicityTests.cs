using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosCalculatorMonotonicityTests
{
    private const int MinuteStep = 15;
    private readonly ChaosCalculator _calculator = new(ChaosScoringPolicy.Default);

    [Fact]
    public void IncreasingWorkMinutesDoesNotDecreaseIndexOrWorkloadScore()
    {
        AssertNonDecreasing(
            "WorkMinutes",
            0,
            900,
            value => CreateInput(workMinutes: value),
            ChaosFactor.Workload);
    }

    [Fact]
    public void IncreasingCommuteMinutesDoesNotDecreaseIndexOrWorkloadScore()
    {
        AssertNonDecreasing(
            "CommuteMinutes",
            0,
            660,
            value => CreateInput(commuteMinutes: value),
            ChaosFactor.Workload);
    }

    [Fact]
    public void IncreasingCommitmentDurationDoesNotDecreaseIndexOrCommitmentsScore()
    {
        AssertNonDecreasing(
            "CommitmentDurationMinutes",
            MinuteStep,
            660,
            value => CreateInput(commitmentMinutes: value),
            ChaosFactor.Commitments);
    }

    [Fact]
    public void IncreasingDesiredBlockDurationDoesNotDecreaseIndexOrTimePressureScore()
    {
        AssertNonDecreasing(
            "DesiredBlockDurationMinutes",
            0,
            ChaosLimits.MinutesPerDay,
            value => CreateInput(
                desiredBlockCount: value == 0 ? 0 : 1,
                desiredBlockDuration: value),
            ChaosFactor.TimePressure);
    }

    [Fact]
    public void AddingDesiredBlocksDoesNotDecreaseIndexOrTimePressureScore()
    {
        ChaosResult? previousResult = null;
        for (var blockCount = 0; blockCount <= ChaosLimits.MaxDesiredBlocks; blockCount++)
        {
            var result = _calculator.Calculate(CreateInput(
                desiredBlockCount: blockCount,
                desiredBlockDuration: 30));

            if (previousResult is not null)
            {
                Assert.True(
                    result.Index >= previousResult.Index,
                    $"Index decreased when desired block count reached {blockCount}: "
                    + $"{previousResult.Index} -> {result.Index}.");
                AssertScoreNonDecreasing(
                    previousResult,
                    result,
                    ChaosFactor.TimePressure,
                    "desired block count",
                    blockCount);
            }

            previousResult = result;
        }
    }

    [Fact]
    public void IncreasingSleepDurationDoesNotIncreaseIndexOrSleepScore()
    {
        AssertNonIncreasing(
            "SleepDurationMinutes",
            0,
            1020,
            value => CreateInput(sleepMinutes: value),
            ChaosFactor.Sleep);
    }

    [Fact]
    public void IncreasingSleepQualityDoesNotIncreaseIndexOrSleepScore()
    {
        ChaosResult? previousResult = null;
        for (var quality = ChaosLimits.MinQuality; quality <= ChaosLimits.MaxQuality; quality++)
        {
            var result = _calculator.Calculate(CreateInput(quality: quality));

            if (previousResult is not null)
            {
                Assert.True(
                    result.Index <= previousResult.Index,
                    $"Index increased when sleep quality reached {quality}: "
                    + $"{previousResult.Index} -> {result.Index}.");
                AssertScoreNonIncreasing(
                    previousResult,
                    result,
                    ChaosFactor.Sleep,
                    "sleep quality",
                    quality);
            }

            previousResult = result;
        }
    }

    [Fact]
    public void SeparatelyConstructedEquivalentInputsProduceIdenticalResults()
    {
        var firstInput = CreateInput();
        var secondInput = CreateInput();

        var firstResult = _calculator.Calculate(firstInput);
        var secondResult = _calculator.Calculate(secondInput);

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

    private void AssertNonDecreasing(
        string inputName,
        int firstValue,
        int lastValue,
        Func<int, ChaosInput> inputFactory,
        ChaosFactor factor)
    {
        ChaosResult? previousResult = null;
        for (var value = firstValue; value <= lastValue; value += MinuteStep)
        {
            var result = _calculator.Calculate(inputFactory(value));

            if (previousResult is not null)
            {
                Assert.True(
                    result.Index >= previousResult.Index,
                    $"Index decreased as {inputName} reached {value}: "
                    + $"{previousResult.Index} -> {result.Index}.");
                AssertScoreNonDecreasing(previousResult, result, factor, inputName, value);
            }

            previousResult = result;
        }
    }

    private void AssertNonIncreasing(
        string inputName,
        int firstValue,
        int lastValue,
        Func<int, ChaosInput> inputFactory,
        ChaosFactor factor)
    {
        ChaosResult? previousResult = null;
        for (var value = firstValue; value <= lastValue; value += MinuteStep)
        {
            var result = _calculator.Calculate(inputFactory(value));

            if (previousResult is not null)
            {
                Assert.True(
                    result.Index <= previousResult.Index,
                    $"Index increased as {inputName} reached {value}: "
                    + $"{previousResult.Index} -> {result.Index}.");
                AssertScoreNonIncreasing(previousResult, result, factor, inputName, value);
            }

            previousResult = result;
        }
    }

    private static void AssertScoreNonDecreasing(
        ChaosResult previousResult,
        ChaosResult result,
        ChaosFactor factor,
        string inputName,
        int value)
    {
        var previousScore = GetScore(previousResult, factor);
        var score = GetScore(result, factor);
        Assert.True(
            score >= previousScore,
            $"{factor} score decreased as {inputName} reached {value}: {previousScore} -> {score}.");
    }

    private static void AssertScoreNonIncreasing(
        ChaosResult previousResult,
        ChaosResult result,
        ChaosFactor factor,
        string inputName,
        int value)
    {
        var previousScore = GetScore(previousResult, factor);
        var score = GetScore(result, factor);
        Assert.True(
            score <= previousScore,
            $"{factor} score increased as {inputName} reached {value}: {previousScore} -> {score}.");
    }

    private static decimal GetScore(ChaosResult result, ChaosFactor factor) =>
        result.Factors.Single(item => item.Factor == factor).Score;

    private static ChaosInput CreateInput(
        int sleepMinutes = 420,
        int quality = 3,
        int workMinutes = 300,
        int commuteMinutes = 60,
        int commitmentMinutes = 60,
        int desiredBlockCount = 1,
        int desiredBlockDuration = 60)
    {
        var commitments = new[] { new FixedCommitment("Commitment", commitmentMinutes) };
        var desiredBlocks = Enumerable.Range(0, desiredBlockCount)
            .Select(_ => new DesiredBlock(DesiredBlockKind.Study, desiredBlockDuration))
            .ToArray();

        return new ChaosInput(
            new SleepInput(sleepMinutes, quality),
            new WorkloadInput(workMinutes, commuteMinutes),
            commitments,
            desiredBlocks);
    }
}
