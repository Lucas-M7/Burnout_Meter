using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class ScheduledBlock
{
    public ScheduledBlock(
        string blockId,
        DesiredBlockKind kind,
        TimeWindow window,
        int placementRank,
        PlacementFacts facts)
    {
        BlockId = ValidateBlockId(blockId);
        if (!Enum.IsDefined(kind))
        {
            throw new DomainValidationException("O tipo do bloco agendado não é válido.");
        }

        Kind = kind;
        Window = window ?? throw new DomainValidationException("A janela do bloco agendado é obrigatória.");
        if (placementRank < 1)
        {
            throw new DomainValidationException("A posição do bloco agendado deve ser maior ou igual a 1.");
        }

        PlacementRank = placementRank;
        Facts = facts ?? throw new DomainValidationException("Os fatos do posicionamento são obrigatórios.");
    }

    public string BlockId { get; }

    public DesiredBlockKind Kind { get; }

    public TimeWindow Window { get; }

    public int PlacementRank { get; }

    public PlacementFacts Facts { get; }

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
