using BurnoutMeter.Domain.Common;
using BurnoutMeter.Domain.Scheduling;

namespace BurnoutMeter.Tests.Domain.Scheduling;

public sealed class TimeWindowTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(0, SchedulingLimits.MinutesPerDay)]
    [InlineData(1439, SchedulingLimits.MinutesPerDay)]
    public void ConstructorAcceptsValidBounds(int startMinute, int endMinute)
    {
        var window = new TimeWindow(startMinute, endMinute);

        Assert.Equal(startMinute, window.StartMinute);
        Assert.Equal(endMinute, window.EndMinute);
        Assert.Equal(endMinute - startMinute, window.DurationMinutes);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 1441)]
    [InlineData(10, 10)]
    [InlineData(11, 10)]
    public void ConstructorRejectsInvalidBounds(int startMinute, int endMinute)
    {
        Assert.Throws<DomainValidationException>(() => new TimeWindow(startMinute, endMinute));
    }

    [Theory]
    [InlineData(60, 120, 120, 180, false)]
    [InlineData(60, 120, 119, 180, true)]
    [InlineData(60, 120, 60, 120, true)]
    [InlineData(60, 120, 30, 60, false)]
    public void OverlapsUsesHalfOpenIntervals(
        int firstStart,
        int firstEnd,
        int secondStart,
        int secondEnd,
        bool expected)
    {
        var first = new TimeWindow(firstStart, firstEnd);
        var second = new TimeWindow(secondStart, secondEnd);

        Assert.Equal(expected, first.Overlaps(second));
    }

    [Theory]
    [InlineData(60, 180, 60, 180, true)]
    [InlineData(60, 180, 90, 150, true)]
    [InlineData(60, 180, 30, 90, false)]
    [InlineData(60, 180, 150, 210, false)]
    public void ContainsChecksBothBounds(
        int outerStart,
        int outerEnd,
        int innerStart,
        int innerEnd,
        bool expected)
    {
        var outer = new TimeWindow(outerStart, outerEnd);
        var inner = new TimeWindow(innerStart, innerEnd);

        Assert.Equal(expected, outer.Contains(inner));
    }

    [Fact]
    public void EqualityIsByValue()
    {
        var first = new TimeWindow(60, 120);
        var equal = new TimeWindow(60, 120);
        var different = new TimeWindow(60, 121);

        Assert.Equal(first, equal);
        Assert.True(first == equal);
        Assert.NotEqual(first, different);
        Assert.True(first != different);
        Assert.Equal(first.GetHashCode(), equal.GetHashCode());
    }

    [Fact]
    public void AwakeWindowCanBeExactlyMinimumDuration()
    {
        var request = new ScheduleRequest(
            new TimeWindow(SchedulingTestHelpers.Hm(6, 0), SchedulingTestHelpers.Hm(7, 0)),
            [],
            []);

        Assert.Equal(SchedulingLimits.MinAwakeMinutes, request.AwakeWindow.DurationMinutes);
    }

    [Fact]
    public void OverlapsAndContainsRejectNullWindow()
    {
        var window = new TimeWindow(60, 120);

        Assert.Throws<DomainValidationException>(() => window.Overlaps(null!));
        Assert.Throws<DomainValidationException>(() => window.Contains(null!));
    }
}
