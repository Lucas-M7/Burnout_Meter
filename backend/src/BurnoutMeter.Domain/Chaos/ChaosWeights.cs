using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosWeights
{
    public ChaosWeights(decimal sleep, decimal workload, decimal commitments, decimal timePressure)
    {
        if (sleep is < 0 or > 1)
        {
            throw new DomainValidationException("The sleep weight must be between 0 and 1.");
        }

        if (workload is < 0 or > 1)
        {
            throw new DomainValidationException("The workload weight must be between 0 and 1.");
        }

        if (commitments is < 0 or > 1)
        {
            throw new DomainValidationException("The commitments weight must be between 0 and 1.");
        }

        if (timePressure is < 0 or > 1)
        {
            throw new DomainValidationException("The time pressure weight must be between 0 and 1.");
        }

        if (sleep + workload + commitments + timePressure != 1m)
        {
            throw new DomainValidationException("Chaos weights must sum exactly to 1.");
        }

        Sleep = sleep;
        Workload = workload;
        Commitments = commitments;
        TimePressure = timePressure;
    }

    public decimal Sleep { get; }

    public decimal Workload { get; }

    public decimal Commitments { get; }

    public decimal TimePressure { get; }
}
