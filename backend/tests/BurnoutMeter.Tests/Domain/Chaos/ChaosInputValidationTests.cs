using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosInputValidationTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(ChaosLimits.MinutesPerDay, ChaosLimits.MaxQuality)]
    public void SleepInputAcceptsBoundaryValues(int durationMinutes, int quality)
    {
        var input = new SleepInput(durationMinutes, quality);

        Assert.Equal(durationMinutes, input.DurationMinutes);
        Assert.Equal(quality, input.Quality);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1441)]
    public void SleepInputRejectsDurationOutsideRange(int durationMinutes)
    {
        Assert.Throws<DomainValidationException>(() => new SleepInput(durationMinutes, 3));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void SleepInputRejectsQualityOutsideRange(int quality)
    {
        Assert.Throws<DomainValidationException>(() => new SleepInput(0, quality));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1440, 1440)]
    public void WorkloadInputAcceptsBoundaryValues(int workMinutes, int commuteMinutes)
    {
        var input = new WorkloadInput(workMinutes, commuteMinutes);

        Assert.Equal(workMinutes, input.WorkMinutes);
        Assert.Equal(commuteMinutes, input.CommuteMinutes);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1441, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 1441)]
    public void WorkloadInputRejectsValuesOutsideRange(int workMinutes, int commuteMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new WorkloadInput(workMinutes, commuteMinutes));
    }

    [Fact]
    public void FixedCommitmentTrimsNameAndAcceptsMaximumLengthAndDuration()
    {
        var name = new string('a', ChaosLimits.MaxNameLength);

        var commitment = new FixedCommitment($" {name} ", ChaosLimits.MinutesPerDay);

        Assert.Equal(name, commitment.Name);
        Assert.Equal(ChaosLimits.MinutesPerDay, commitment.DurationMinutes);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FixedCommitmentRejectsBlankName(string name)
    {
        Assert.Throws<DomainValidationException>(() => new FixedCommitment(name, 1));
    }

    [Fact]
    public void FixedCommitmentRejectsNullName()
    {
        Assert.Throws<DomainValidationException>(() => new FixedCommitment(null!, 1));
    }

    [Fact]
    public void FixedCommitmentRejectsNameLongerThanMaximum()
    {
        var name = new string('a', ChaosLimits.MaxNameLength + 1);

        Assert.Throws<DomainValidationException>(() => new FixedCommitment(name, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public void FixedCommitmentRejectsDurationOutsideRange(int durationMinutes)
    {
        Assert.Throws<DomainValidationException>(() => new FixedCommitment("Compromisso", durationMinutes));
    }

    [Theory]
    [InlineData(DesiredBlockKind.Study)]
    [InlineData(DesiredBlockKind.Workout)]
    [InlineData(DesiredBlockKind.Other)]
    public void DesiredBlockAcceptsDefinedKindsAndBoundaryDuration(DesiredBlockKind kind)
    {
        var block = new DesiredBlock(kind, ChaosLimits.MinutesPerDay);

        Assert.Equal(kind, block.Kind);
        Assert.Equal(ChaosLimits.MinutesPerDay, block.DurationMinutes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public void DesiredBlockRejectsDurationOutsideRange(int durationMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new DesiredBlock(DesiredBlockKind.Study, durationMinutes));
    }

    [Fact]
    public void DesiredBlockRejectsUndefinedKind()
    {
        Assert.Throws<DomainValidationException>(
            () => new DesiredBlock((DesiredBlockKind)99, 1));
    }

    [Fact]
    public void ChaosInputAcceptsMaximumListSizesAndDayTotalAtLimit()
    {
        var commitments = new List<FixedCommitment>
        {
            new("Compromisso", ChaosLimits.MinutesPerDay - ChaosLimits.MaxCommitments + 1)
        };
        commitments.AddRange(
            Enumerable.Range(1, ChaosLimits.MaxCommitments - 1)
                .Select(index => new FixedCommitment($"Compromisso {index}", 1)));
        var desiredBlocks = Enumerable.Range(0, ChaosLimits.MaxDesiredBlocks)
            .Select(_ => new DesiredBlock(DesiredBlockKind.Study, 1))
            .ToList();

        var input = new ChaosInput(
            new SleepInput(0, ChaosLimits.MinQuality),
            new WorkloadInput(0, 0),
            commitments,
            desiredBlocks);

        Assert.Equal(ChaosLimits.MaxCommitments, input.Commitments.Count);
        Assert.Equal(ChaosLimits.MaxDesiredBlocks, input.DesiredBlocks.Count);
        Assert.Equal(ChaosLimits.MinutesPerDay, input.TotalCommitmentMinutes);
        Assert.Equal(ChaosLimits.MaxDesiredBlocks, input.TotalDesiredMinutes);
    }

    [Fact]
    public void ChaosInputAcceptsMaximumSleepAndMaximumQuality()
    {
        var input = new ChaosInput(
            new SleepInput(ChaosLimits.MinutesPerDay, ChaosLimits.MaxQuality),
            new WorkloadInput(0, 0),
            [],
            []);

        Assert.Equal(ChaosLimits.MinutesPerDay, input.Sleep.DurationMinutes);
        Assert.Equal(ChaosLimits.MaxQuality, input.Sleep.Quality);
    }

    [Fact]
    public void ChaosInputRejectsTooManyCommitments()
    {
        var commitments = Enumerable.Range(0, ChaosLimits.MaxCommitments + 1)
            .Select(index => new FixedCommitment($"Compromisso {index}", 1))
            .ToList();

        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(new SleepInput(0, 1), new WorkloadInput(0, 0), commitments, []));
    }

    [Fact]
    public void ChaosInputRejectsTooManyDesiredBlocks()
    {
        var desiredBlocks = Enumerable.Range(0, ChaosLimits.MaxDesiredBlocks + 1)
            .Select(_ => new DesiredBlock(DesiredBlockKind.Study, 1))
            .ToList();

        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(new SleepInput(0, 1), new WorkloadInput(0, 0), [], desiredBlocks));
    }

    [Fact]
    public void ChaosInputRejectsDayTotalAboveLimit()
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(
                new SleepInput(ChaosLimits.MinutesPerDay, 1),
                new WorkloadInput(1, 0),
                [],
                []));
    }

    [Fact]
    public void ChaosInputRejectsNullArguments()
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(null!, new WorkloadInput(0, 0), [], []));
        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(new SleepInput(0, 1), null!, [], []));
        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(new SleepInput(0, 1), new WorkloadInput(0, 0), null!, []));
        Assert.Throws<DomainValidationException>(
            () => new ChaosInput(new SleepInput(0, 1), new WorkloadInput(0, 0), [], null!));
    }

    [Fact]
    public void ChaosInputCopiesListsSoLaterChangesDoNotAffectIt()
    {
        var commitments = new List<FixedCommitment> { new("Compromisso", 30) };
        var desiredBlocks = new List<DesiredBlock> { new(DesiredBlockKind.Workout, 45) };

        var input = new ChaosInput(
            new SleepInput(0, 1),
            new WorkloadInput(0, 0),
            commitments,
            desiredBlocks);

        commitments.Clear();
        commitments.Add(new FixedCommitment("Outro", 60));
        desiredBlocks.Clear();
        desiredBlocks.Add(new DesiredBlock(DesiredBlockKind.Study, 90));

        Assert.Single(input.Commitments);
        Assert.Equal("Compromisso", input.Commitments[0].Name);
        Assert.Single(input.DesiredBlocks);
        Assert.Equal(DesiredBlockKind.Workout, input.DesiredBlocks[0].Kind);
        Assert.Equal(30, input.TotalCommitmentMinutes);
        Assert.Equal(45, input.TotalDesiredMinutes);
    }
}
