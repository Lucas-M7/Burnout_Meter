using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class SchedulableBlock
{
    public SchedulableBlock(
        string id,
        DesiredBlockKind kind,
        int durationMinutes,
        BlockPriority priority)
    {
        if (id is null)
        {
            throw new DomainValidationException("O identificador do bloco é obrigatório.");
        }

        var trimmedId = id.Trim();
        if (trimmedId.Length == 0 || trimmedId.Length > SchedulingLimits.MaxIdLength)
        {
            throw new DomainValidationException(
                $"O identificador do bloco deve conter entre 1 e {SchedulingLimits.MaxIdLength} caracteres.");
        }

        if (!Enum.IsDefined(kind))
        {
            throw new DomainValidationException("O tipo do bloco agendável não é válido.");
        }

        if (durationMinutes is < 1 or > SchedulingLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A duração do bloco deve estar entre 1 e {SchedulingLimits.MinutesPerDay} minutos.");
        }

        if (!Enum.IsDefined(priority))
        {
            throw new DomainValidationException("A prioridade do bloco não é válida.");
        }

        Id = trimmedId;
        Kind = kind;
        DurationMinutes = durationMinutes;
        Priority = priority;
    }

    public string Id { get; }

    public DesiredBlockKind Kind { get; }

    public int DurationMinutes { get; }

    public BlockPriority Priority { get; }
}
