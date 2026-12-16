using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class UnscheduledBlock
{
    public UnscheduledBlock(
        string blockId,
        DesiredBlockKind kind,
        int durationMinutes,
        UnscheduledReason reason)
    {
        BlockId = ValidateBlockId(blockId);
        if (!Enum.IsDefined(kind))
        {
            throw new DomainValidationException("O tipo do bloco não agendado não é válido.");
        }

        if (durationMinutes is < 1 or > SchedulingLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A duração do bloco deve estar entre 1 e {SchedulingLimits.MinutesPerDay} minutos.");
        }

        if (!Enum.IsDefined(reason))
        {
            throw new DomainValidationException("O motivo do não agendamento não é válido.");
        }

        Kind = kind;
        DurationMinutes = durationMinutes;
        Reason = reason;
    }

    public string BlockId { get; }

    public DesiredBlockKind Kind { get; }

    public int DurationMinutes { get; }

    public UnscheduledReason Reason { get; }

    private static string ValidateBlockId(string blockId)
    {
        if (blockId is null)
        {
            throw new DomainValidationException("O identificador do bloco é obrigatório.");
        }

        var trimmedId = blockId.Trim();
        if (trimmedId.Length == 0 || trimmedId.Length > SchedulingLimits.MaxIdLength)
        {
            throw new DomainValidationException(
                $"O identificador do bloco deve conter entre 1 e {SchedulingLimits.MaxIdLength} caracteres.");
        }

        return trimmedId;
    }
}
