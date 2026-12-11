using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class DesiredBlock
{
    public DesiredBlock(DesiredBlockKind kind, int durationMinutes)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new DomainValidationException("O tipo do bloco desejado não é válido.");
        }

        if (durationMinutes is < 1 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A duração do bloco desejado deve estar entre 1 e {ChaosLimits.MinutesPerDay} minutos.");
        }

        Kind = kind;
        DurationMinutes = durationMinutes;
    }

    public DesiredBlockKind Kind { get; }

    public int DurationMinutes { get; }
}
