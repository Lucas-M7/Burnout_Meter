using BurnoutMeter.Domain.Common;
using BurnoutMeter.Domain.Scheduling;

namespace BurnoutMeter.Tests.Domain.Scheduling;

public sealed class ScheduleResultTests
{
    [Fact]
    public void PlacementFactsAcceptsBoundaryValues()
    {
        var facts = new PlacementFacts(DayPart.Night, true, 0, 0, 0);

        Assert.Equal(DayPart.Night, facts.DayPart);
        Assert.True(facts.InPreferredDayPart);
        Assert.Equal(0, facts.AffinityScore);
        Assert.Equal(0, facts.MinutesFromWake);
        Assert.Equal(0, facts.MinutesToBedtime);
        Assert.Equal(100, new PlacementFacts(DayPart.Morning, false, 100, 1, 1).AffinityScore);
    }

    [Fact]
    public void PlacementFactsRejectsUndefinedDayPart()
    {
        Assert.Throws<DomainValidationException>(
            () => new PlacementFacts((DayPart)99, false, 50, 0, 0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void PlacementFactsRejectsAffinityOutsideRange(int affinityScore)
    {
        Assert.Throws<DomainValidationException>(
            () => new PlacementFacts(DayPart.Morning, false, affinityScore, 0, 0));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void PlacementFactsRejectsNegativeElapsedMinutes(int minutesFromWake, int minutesToBedtime)
    {
        Assert.Throws<DomainValidationException>(
            () => new PlacementFacts(
                DayPart.Morning,
                false,
                50,
                minutesFromWake,
                minutesToBedtime));
    }

    [Fact]
    public void ScheduledBlockAcceptsValidValuesAndTrimsId()
    {
        var facts = Facts();
        var block = new ScheduledBlock(" study-1 ", DesiredBlockKind.Study, Window(60, 120), 1, facts);

        Assert.Equal("study-1", block.BlockId);
        Assert.Equal(DesiredBlockKind.Study, block.Kind);
        Assert.Equal(Window(60, 120), block.Window);
        Assert.Equal(1, block.PlacementRank);
        Assert.Same(facts, block.Facts);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ScheduledBlockRejectsBlankId(string blockId)
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock(blockId, DesiredBlockKind.Study, Window(60, 120), 1, Facts()));
    }

    [Fact]
    public void ScheduledBlockRejectsNullOrOverlongId()
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock(null!, DesiredBlockKind.Study, Window(60, 120), 1, Facts()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock(
                new string('i', SchedulingLimits.MaxIdLength + 1),
                DesiredBlockKind.Study,
                Window(60, 120),
                1,
                Facts()));
    }

    [Fact]
    public void ScheduledBlockRejectsUndefinedKind()
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock("block", (DesiredBlockKind)99, Window(60, 120), 1, Facts()));
    }

    [Fact]
    public void ScheduledBlockRejectsNullWindowAndFacts()
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock("block", DesiredBlockKind.Study, null!, 1, Facts()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock("block", DesiredBlockKind.Study, Window(60, 120), 1, null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ScheduledBlockRejectsPlacementRankBelowOne(int placementRank)
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduledBlock(
                "block",
                DesiredBlockKind.Study,
                Window(60, 120),
                placementRank,
                Facts()));
    }

    [Fact]
    public void UnscheduledBlockAcceptsValidValues()
    {
        var block = new UnscheduledBlock(
            "block",
            DesiredBlockKind.Workout,
            SchedulingLimits.MinutesPerDay,
            UnscheduledReason.NoSlotAvailable);

        Assert.Equal("block", block.BlockId);
        Assert.Equal(DesiredBlockKind.Workout, block.Kind);
        Assert.Equal(SchedulingLimits.MinutesPerDay, block.DurationMinutes);
        Assert.Equal(UnscheduledReason.NoSlotAvailable, block.Reason);
    }

    [Fact]
    public void UnscheduledBlockRejectsNullOrInvalidId()
    {
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock(null!, DesiredBlockKind.Study, 1, UnscheduledReason.NoSlotAvailable));
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock(" ", DesiredBlockKind.Study, 1, UnscheduledReason.NoSlotAvailable));
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock(
                new string('i', SchedulingLimits.MaxIdLength + 1),
                DesiredBlockKind.Study,
                1,
                UnscheduledReason.NoSlotAvailable));
    }

    [Fact]
    public void UnscheduledBlockRejectsUndefinedKindAndReason()
    {
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock("block", (DesiredBlockKind)99, 1, UnscheduledReason.NoSlotAvailable));
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock("block", DesiredBlockKind.Study, 1, (UnscheduledReason)99));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public void UnscheduledBlockRejectsDurationOutsideRange(int durationMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new UnscheduledBlock(
                "block",
                DesiredBlockKind.Study,
                durationMinutes,
                UnscheduledReason.NoSlotAvailable));
    }

    [Theory]
    [InlineData(-1, 0, 0, 0)]
    [InlineData(1441, 0, 0, 0)]
    [InlineData(0, -1, 0, 0)]
    [InlineData(0, 1441, 0, 0)]
    [InlineData(0, 0, -1, 0)]
    [InlineData(0, 0, 1441, 0)]
    [InlineData(0, 0, 0, -1)]
    [InlineData(0, 0, 0, 1441)]
    public void ScheduleSummaryRejectsValuesOutsideRange(
        int scheduledMinutes,
        int unscheduledMinutes,
        int remainingFreeMinutes,
        int longestFreeWindowMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduleSummary(
                scheduledMinutes,
                unscheduledMinutes,
                remainingFreeMinutes,
                longestFreeWindowMinutes));
    }

    [Fact]
    public void ScheduleSummaryAcceptsBoundaryValues()
    {
        var summary = new ScheduleSummary(0, 0, 0, 0);
        var maximumSummary = new ScheduleSummary(1440, 1440, 1440, 1440);

        Assert.Equal(0, summary.ScheduledMinutes);
        Assert.Equal(1440, maximumSummary.LongestFreeWindowMinutes);
    }

    [Fact]
    public void ScheduleResultAcceptsOrderedNonOverlappingCollections()
    {
        var result = Result(
            [
                Block("first", 60, 90),
                Block("second", 100, 120)
            ],
            [Unscheduled("third")],
            [Window(0, 60), Window(120, 180)]);

        Assert.Equal(2, result.Scheduled.Count);
        Assert.Single(result.Unscheduled);
        Assert.Equal(2, result.RemainingFreeWindows.Count);
        Assert.NotNull(result.Summary);
    }

    [Fact]
    public void ScheduleResultRejectsNullListsSummaryAndElements()
    {
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult(null!, [], [], Summary()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([], null!, [], Summary()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([], [], null!, Summary()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([], [], [], null!));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([null!], [], [], Summary()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([], [null!], [], Summary()));
        Assert.Throws<DomainValidationException>(
            () => new ScheduleResult([], [], [null!], Summary()));
    }

    [Fact]
    public void ScheduleResultRejectsScheduledBlocksOutOfOrder()
    {
        Assert.Throws<DomainValidationException>(
            () => Result([Block("later", 120, 150), Block("earlier", 60, 90)], [], []));
    }

    [Fact]
    public void ScheduleResultRejectsOverlappingScheduledBlocks()
    {
        Assert.Throws<DomainValidationException>(
            () => Result([Block("first", 60, 100), Block("second", 99, 120)], [], []));
    }

    [Fact]
    public void ScheduleResultRejectsRemainingFreeWindowsOutOfOrder()
    {
        Assert.Throws<DomainValidationException>(
            () => Result([], [], [Window(120, 150), Window(60, 90)]));
    }

    [Fact]
    public void ScheduleResultRejectsOverlappingRemainingFreeWindows()
    {
        Assert.Throws<DomainValidationException>(
            () => Result([], [], [Window(60, 100), Window(99, 120)]));
    }

    [Fact]
    public void ScheduleResultRejectsDuplicateBlockIdsAcrossBothLists()
    {
        Assert.Throws<DomainValidationException>(
            () => Result([Block("same", 60, 90)], [Unscheduled("same")], []));
    }

    [Fact]
    public void ScheduleResultUsesOrdinalBlockIdComparison()
    {
        var result = Result([Block("a", 60, 90)], [Unscheduled("A")], []);

        Assert.Single(result.Scheduled);
        Assert.Single(result.Unscheduled);
    }

    [Fact]
    public void ScheduleResultCopiesInputLists()
    {
        var scheduled = new List<ScheduledBlock> { Block("first", 60, 90) };
        var unscheduled = new List<UnscheduledBlock> { Unscheduled("second") };
        var freeWindows = new List<TimeWindow> { Window(90, 120) };

        var result = new ScheduleResult(scheduled, unscheduled, freeWindows, Summary());
        scheduled.Clear();
        unscheduled.Clear();
        freeWindows.Clear();

        Assert.Single(result.Scheduled);
        Assert.Single(result.Unscheduled);
        Assert.Single(result.RemainingFreeWindows);
        Assert.Throws<NotSupportedException>(() => ((IList<ScheduledBlock>)result.Scheduled).Clear());
    }

    private static ScheduleResult Result(
        IReadOnlyList<ScheduledBlock> scheduled,
        IReadOnlyList<UnscheduledBlock> unscheduled,
        IReadOnlyList<TimeWindow> freeWindows) =>
        new(scheduled, unscheduled, freeWindows, Summary());

    private static ScheduledBlock Block(string id, int startMinute, int endMinute) =>
        new(id, DesiredBlockKind.Study, Window(startMinute, endMinute), 1, Facts());

    private static UnscheduledBlock Unscheduled(string id) =>
        new(id, DesiredBlockKind.Study, 1, UnscheduledReason.NoSlotAvailable);

    private static TimeWindow Window(int startMinute, int endMinute) => new(startMinute, endMinute);

    private static PlacementFacts Facts() => new(DayPart.Morning, true, 100, 0, 0);

    private static ScheduleSummary Summary() => new(0, 0, 0, 0);
}
