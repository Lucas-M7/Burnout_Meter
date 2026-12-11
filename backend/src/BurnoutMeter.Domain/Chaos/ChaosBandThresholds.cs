using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosBandThresholds
{
    public ChaosBandThresholds(int manageableFrom, int chaoticFrom, int criticalFrom, int survivalFrom)
    {
        if (manageableFrom is < 1 or > 100
            || chaoticFrom is < 1 or > 100
            || criticalFrom is < 1 or > 100
            || survivalFrom is < 1 or > 100)
        {
            throw new DomainValidationException("Chaos band thresholds must be between 1 and 100.");
        }

        if (manageableFrom >= chaoticFrom
            || chaoticFrom >= criticalFrom
            || criticalFrom >= survivalFrom)
        {
            throw new DomainValidationException("Chaos band thresholds must be strictly increasing.");
        }

        ManageableFrom = manageableFrom;
        ChaoticFrom = chaoticFrom;
        CriticalFrom = criticalFrom;
        SurvivalFrom = survivalFrom;
    }

    public int ManageableFrom { get; }

    public int ChaoticFrom { get; }

    public int CriticalFrom { get; }

    public int SurvivalFrom { get; }

    public ChaosBand Classify(int index)
    {
        if (index is < 0 or > 100)
        {
            throw new DomainValidationException("The chaos index must be between 0 and 100.");
        }

        if (index < ManageableFrom)
        {
            return ChaosBand.Calm;
        }

        if (index < ChaoticFrom)
        {
            return ChaosBand.Manageable;
        }

        if (index < CriticalFrom)
        {
            return ChaosBand.Chaotic;
        }

        if (index < SurvivalFrom)
        {
            return ChaosBand.Critical;
        }

        return ChaosBand.Survival;
    }
}
