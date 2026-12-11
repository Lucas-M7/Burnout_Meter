using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosInput
{
    public ChaosInput(
        SleepInput sleep,
        WorkloadInput workload,
        IReadOnlyList<FixedCommitment> commitments,
        IReadOnlyList<DesiredBlock> desiredBlocks)
    {
        Sleep = sleep ?? throw new DomainValidationException("Os dados de sono são obrigatórios.");
        Workload = workload ?? throw new DomainValidationException("Os dados de carga de trabalho são obrigatórios.");

        if (commitments is null)
        {
            throw new DomainValidationException("A lista de compromissos não pode ser nula.");
        }

        if (desiredBlocks is null)
        {
            throw new DomainValidationException("A lista de blocos desejados não pode ser nula.");
        }

        if (commitments.Count > ChaosLimits.MaxCommitments)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {ChaosLimits.MaxCommitments} compromissos.");
        }

        if (desiredBlocks.Count > ChaosLimits.MaxDesiredBlocks)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {ChaosLimits.MaxDesiredBlocks} blocos desejados.");
        }

        var commitmentsCopy = new FixedCommitment[commitments.Count];
        for (var index = 0; index < commitments.Count; index++)
        {
            commitmentsCopy[index] = commitments[index]
                ?? throw new DomainValidationException("A lista de compromissos não pode conter itens nulos.");
        }

        var desiredBlocksCopy = new DesiredBlock[desiredBlocks.Count];
        for (var index = 0; index < desiredBlocks.Count; index++)
        {
            desiredBlocksCopy[index] = desiredBlocks[index]
                ?? throw new DomainValidationException("A lista de blocos desejados não pode conter itens nulos.");
        }

        TotalCommitmentMinutes = commitmentsCopy.Sum(commitment => commitment.DurationMinutes);
        TotalDesiredMinutes = desiredBlocksCopy.Sum(block => block.DurationMinutes);

        var totalDayMinutes = (long)Sleep.DurationMinutes
            + Workload.WorkMinutes
            + Workload.CommuteMinutes
            + TotalCommitmentMinutes;
        if (totalDayMinutes > ChaosLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"Sono, trabalho, deslocamento e compromissos não podem exceder {ChaosLimits.MinutesPerDay} minutos no total.");
        }

        Commitments = Array.AsReadOnly(commitmentsCopy);
        DesiredBlocks = Array.AsReadOnly(desiredBlocksCopy);
    }

    public SleepInput Sleep { get; }

    public WorkloadInput Workload { get; }

    public IReadOnlyList<FixedCommitment> Commitments { get; }

    public IReadOnlyList<DesiredBlock> DesiredBlocks { get; }

    public int TotalCommitmentMinutes { get; }

    public int TotalDesiredMinutes { get; }
}
