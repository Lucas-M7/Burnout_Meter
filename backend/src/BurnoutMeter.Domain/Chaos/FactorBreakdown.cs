using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class FactorBreakdown
{
    public FactorBreakdown(ChaosFactor factor, decimal score, decimal weight, decimal contribution)
    {
        if (!Enum.IsDefined(factor))
        {
            throw new DomainValidationException("The chaos factor must be a defined value.");
        }

        if (score is < 0 or > 100)
        {
            throw new DomainValidationException("The factor score must be between 0 and 100.");
        }

        if (weight is < 0 or > 1)
        {
            throw new DomainValidationException("The factor weight must be between 0 and 1.");
        }

        if (contribution is < 0 or > 100)
        {
            throw new DomainValidationException("The factor contribution must be between 0 and 100.");
        }

        Factor = factor;
        Score = score;
        Weight = weight;
        Contribution = contribution;
    }

    public ChaosFactor Factor { get; }

    public decimal Score { get; }

    public decimal Weight { get; }

    public decimal Contribution { get; }
}
