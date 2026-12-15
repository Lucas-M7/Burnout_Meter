using BurnoutMeter.Domain.Chaos;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosLimitsTests
{
    [Fact]
    public void ConstantsHaveExpectedValues()
    {
        Assert.Equal(1440, ChaosLimits.MinutesPerDay);
        Assert.Equal(5, ChaosLimits.MaxQuality);
    }
}
