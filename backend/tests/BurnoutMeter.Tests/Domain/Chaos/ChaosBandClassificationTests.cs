using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosBandClassificationTests
{
    [Theory]
    [InlineData(0, ChaosBand.Calm)]
    [InlineData(24, ChaosBand.Calm)]
    [InlineData(25, ChaosBand.Manageable)]
    [InlineData(49, ChaosBand.Manageable)]
    [InlineData(50, ChaosBand.Chaotic)]
    [InlineData(69, ChaosBand.Chaotic)]
    [InlineData(70, ChaosBand.Critical)]
    [InlineData(84, ChaosBand.Critical)]
    [InlineData(85, ChaosBand.Survival)]
    [InlineData(100, ChaosBand.Survival)]
    public void ClassifyReturnsBandAtExpectedLimits(int index, ChaosBand expectedBand)
    {
        var band = ChaosScoringPolicy.Default.Bands.Classify(index);

        Assert.Equal(expectedBand, band);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ClassifyRejectsIndexOutsideRange(int index)
    {
        Assert.Throws<DomainValidationException>(
            () => ChaosScoringPolicy.Default.Bands.Classify(index));
    }
}
