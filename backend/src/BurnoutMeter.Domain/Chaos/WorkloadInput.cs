using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class WorkloadInput
{
    public WorkloadInput(int workMinutes, int commuteMinutes)
    {
        if (workMinutes is < 0 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"O tempo de trabalho deve estar entre 0 e {ChaosLimits.MinutesPerDay} minutos.");
        }

        if (commuteMinutes is < 0 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"O tempo de deslocamento deve estar entre 0 e {ChaosLimits.MinutesPerDay} minutos.");
        }

        WorkMinutes = workMinutes;
        CommuteMinutes = commuteMinutes;
    }

    public int WorkMinutes { get; }

    public int CommuteMinutes { get; }
}
