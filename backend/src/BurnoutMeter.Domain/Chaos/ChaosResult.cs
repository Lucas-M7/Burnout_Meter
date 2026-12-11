using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosResult
{
    public ChaosResult(
        int index,
        ChaosBand band,
        IReadOnlyList<FactorBreakdown> factors,
        int freeMinutes)
    {
        if (index is < 0 or > 100)
        {
            throw new DomainValidationException("The chaos index must be between 0 and 100.");
        }

        if (!Enum.IsDefined(band))
        {
            throw new DomainValidationException("The chaos band must be a defined value.");
        }

        if (factors is null)
        {
            throw new DomainValidationException("The factor list cannot be null.");
        }

        if (factors.Count != 4)
        {
            throw new DomainValidationException("The factor list must contain exactly four items.");
        }

        if (freeMinutes is < 0 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"Free minutes must be between 0 and {ChaosLimits.MinutesPerDay}.");
        }

        var factorsCopy = new FactorBreakdown[factors.Count];
        var seenFactors = new HashSet<ChaosFactor>();
        for (var position = 0; position < factors.Count; position++)
        {
            var factorBreakdown = factors[position]
                ?? throw new DomainValidationException("The factor list cannot contain null items.");

            if (!seenFactors.Add(factorBreakdown.Factor))
            {
                throw new DomainValidationException("The factor list cannot contain duplicate factors.");
            }

            factorsCopy[position] = factorBreakdown;
        }

        Index = index;
        Band = band;
        Factors = Array.AsReadOnly(factorsCopy);
        FreeMinutes = freeMinutes;
    }

    public int Index { get; }

    public ChaosBand Band { get; }

    public IReadOnlyList<FactorBreakdown> Factors { get; }

    public int FreeMinutes { get; }
}
