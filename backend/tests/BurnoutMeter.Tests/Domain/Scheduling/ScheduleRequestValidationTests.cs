using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;
using BurnoutMeter.Domain.Scheduling;

namespace BurnoutMeter.Tests.Domain.Scheduling;

public sealed class ScheduleRequestValidationTests
{
    [Fact]
    public void AcceptsMaximumCountsAndTrimmedMaximumLengthText()
    {
        var awake = new TimeWindow(0, SchedulingLimits.MinutesPerDay);
        var label = new string('l', SchedulingLimits.MaxLabelLength);
        var id = new string('i', SchedulingLimits.MaxIdLength);
        var busy = Enumerable.Range(0, SchedulingLimits.MaxBusyIntervals)
            .Select(index => new BusyInterval(
                BusyKind.Work,
                $" {label} ",
                new TimeWindow(index * 2, index * 2 + 1)))
            .ToList();
        var blocks = Enumerable.Range(0, SchedulingLimits.MaxBlocks)
            .Select(index => new SchedulableBlock(
                $"{id[..^1]}{index}",
                DesiredBlockKind.Study,
                1,
                BlockPriority.Normal))
            .ToList();

        var request = new ScheduleRequest(awake, busy, blocks);

        Assert.Equal(SchedulingLimits.MaxBusyIntervals, request.Busy.Count);
        Assert.Equal(SchedulingLimits.MaxBlocks, request.Blocks.Count);
        Assert.Equal(label, request.Busy[0].Label);
        Assert.Equal(id[..^1] + "0", request.Blocks[0].Id);
    }

    [Fact]
    public void AcceptsBusyIntervalsTouchingWindowEdgesAndEachOther()
    {
        var awake = new TimeWindow(100, 200);
        var busy = new[]
        {
            new BusyInterval(BusyKind.Work, "A", new TimeWindow(100, 120)),
            new BusyInterval(BusyKind.Commute, "B", new TimeWindow(120, 140)),
            new BusyInterval(BusyKind.Commitment, "C", new TimeWindow(180, 200))
        };

        var request = new ScheduleRequest(awake, busy, []);

        Assert.Equal(3, request.Busy.Count);
    }

    [Fact]
    public void AcceptsIdsThatDifferOnlyByCase()
    {
        var request = new ScheduleRequest(
            AwakeWindow(),
            [],
            [
                Block("a"),
                Block("A")
            ]);

        Assert.Equal(2, request.Blocks.Count);
    }

    [Theory]
    [InlineData(60, 119)]
    public void RejectsAwakeWindowShorterThanMinimum(int startMinute, int endMinute)
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(new TimeWindow(startMinute, endMinute), [], []));
    }

    [Theory]
    [InlineData(90, 110)]
    [InlineData(190, 210)]
    public void RejectsBusyIntervalOutsideAwakeWindow(int startMinute, int endMinute)
    {
        var awake = new TimeWindow(100, 200);
        var busy = new BusyInterval(BusyKind.Work, "Trabalho", new TimeWindow(startMinute, endMinute));

        Assert.Throws<DomainValidationException>(() => new ScheduleRequest(awake, [busy], []));
    }

    [Fact]
    public void RejectsOverlappingBusyIntervals()
    {
        var busy = new[]
        {
            new BusyInterval(BusyKind.Work, "A", new TimeWindow(100, 121)),
            new BusyInterval(BusyKind.Commitment, "B", new TimeWindow(120, 140))
        };

        Assert.Throws<DomainValidationException>(() => new ScheduleRequest(AwakeWindow(), busy, []));
    }

    [Fact]
    public void RejectsDuplicateBlockIdsUsingOrdinalComparison()
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), [], [Block("same"), Block("same")]));
    }

    [Fact]
    public void RejectsMoreThanMaximumCounts()
    {
        var tooManyBusy = Enumerable.Range(0, SchedulingLimits.MaxBusyIntervals + 1)
            .Select(index => new BusyInterval(
                BusyKind.Work,
                $"Ocupado {index}",
                new TimeWindow(index * 2, index * 2 + 1)))
            .ToArray();
        var tooManyBlocks = Enumerable.Range(0, SchedulingLimits.MaxBlocks + 1)
            .Select(index => Block($"bloco-{index}"))
            .ToArray();

        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(new TimeWindow(0, SchedulingLimits.MinutesPerDay), tooManyBusy, []));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), [], tooManyBlocks));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void RejectsBlankBlockId(string id)
    {
        Assert.Throws<DomainValidationException>(
            () => new SchedulableBlock(id, DesiredBlockKind.Study, 1, BlockPriority.Normal));
    }

    [Fact]
    public void RejectsBlockIdLongerThanMaximum()
    {
        var id = new string('i', SchedulingLimits.MaxIdLength + 1);

        Assert.Throws<DomainValidationException>(
            () => new SchedulableBlock(id, DesiredBlockKind.Study, 1, BlockPriority.Normal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public void RejectsBlockDurationOutsideRange(int durationMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new SchedulableBlock("bloco", DesiredBlockKind.Study, durationMinutes, BlockPriority.Normal));
    }

    [Fact]
    public void RejectsUndefinedEnumValues()
    {
        Assert.Throws<DomainValidationException>(
            () => new BusyInterval((BusyKind)99, "Ocupado", new TimeWindow(10, 20)));
        Assert.Throws<DomainValidationException>(
            () => new SchedulableBlock("bloco", (DesiredBlockKind)99, 1, BlockPriority.Normal));
        Assert.Throws<DomainValidationException>(
            () => new SchedulableBlock("bloco", DesiredBlockKind.Study, 1, (BlockPriority)99));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BusyIntervalRejectsBlankLabel(string label)
    {
        Assert.Throws<DomainValidationException>(
            () => new BusyInterval(BusyKind.Work, label, new TimeWindow(10, 20)));
    }

    [Fact]
    public void BusyIntervalRejectsLabelLongerThanMaximum()
    {
        var label = new string('l', SchedulingLimits.MaxLabelLength + 1);

        Assert.Throws<DomainValidationException>(
            () => new BusyInterval(BusyKind.Work, label, new TimeWindow(10, 20)));
    }

    [Fact]
    public void ConstructorsRejectNullArgumentsAndElements()
    {
        Assert.Throws<DomainValidationException>(
            () => new BusyInterval(BusyKind.Work, null!, new TimeWindow(10, 20)));
        Assert.Throws<DomainValidationException>(
            () => new BusyInterval(BusyKind.Work, "Ocupado", null!));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(null!, [], []));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), null!, []));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), [], null!));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), [null!], []));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleRequest(AwakeWindow(), [], [null!]));
    }

    [Fact]
    public void CopiesInputListsSoLaterChangesDoNotAffectRequest()
    {
        var busy = new List<BusyInterval>
        {
            new(BusyKind.Work, "Trabalho", new TimeWindow(100, 120))
        };
        var blocks = new List<SchedulableBlock> { Block("original") };

        var request = new ScheduleRequest(AwakeWindow(), busy, blocks);

        busy.Clear();
        busy.Add(new BusyInterval(BusyKind.Commute, "Outro", new TimeWindow(130, 150)));
        blocks.Clear();
        blocks.Add(Block("novo"));

        Assert.Single(request.Busy);
        Assert.Equal("Trabalho", request.Busy[0].Label);
        Assert.Single(request.Blocks);
        Assert.Equal("original", request.Blocks[0].Id);
    }

    [Fact]
    public void TrimsBlockId()
    {
        var block = Block(" id ");

        Assert.Equal("id", block.Id);
    }

    private static TimeWindow AwakeWindow() => new(0, SchedulingLimits.MinutesPerDay);

    private static SchedulableBlock Block(string id) =>
        new(id, DesiredBlockKind.Study, 1, BlockPriority.Normal);
}
