using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class SleepInput
{
    public SleepInput(int durationMinutes, int quality)
    {
        if (durationMinutes is < 0 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A duração do sono deve estar entre 0 e {ChaosLimits.MinutesPerDay} minutos.");
        }

        if (quality is < ChaosLimits.MinQuality or > ChaosLimits.MaxQuality)
        {
            throw new DomainValidationException(
                $"A qualidade do sono deve estar entre {ChaosLimits.MinQuality} e {ChaosLimits.MaxQuality}.");
        }

        DurationMinutes = durationMinutes;
        Quality = quality;
    }

    public int DurationMinutes { get; }

    public int Quality { get; }
}
