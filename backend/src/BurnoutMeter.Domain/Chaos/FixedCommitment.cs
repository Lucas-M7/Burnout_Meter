using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class FixedCommitment
{
    public FixedCommitment(string name, int durationMinutes)
    {
        if (name is null)
        {
            throw new DomainValidationException("O nome do compromisso não pode ser nulo.");
        }

        var trimmedName = name.Trim();
        if (trimmedName.Length == 0)
        {
            throw new DomainValidationException("O nome do compromisso não pode ser vazio ou em branco.");
        }

        if (trimmedName.Length > ChaosLimits.MaxNameLength)
        {
            throw new DomainValidationException(
                $"O nome do compromisso deve ter no máximo {ChaosLimits.MaxNameLength} caracteres.");
        }

        if (durationMinutes is < 1 or > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A duração do compromisso deve estar entre 1 e {ChaosLimits.MinutesPerDay} minutos.");
        }

        Name = trimmedName;
        DurationMinutes = durationMinutes;
    }

    public string Name { get; }

    public int DurationMinutes { get; }
}
