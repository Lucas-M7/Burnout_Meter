using System.Collections.ObjectModel;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public static class ChaosLimits
{
    public const int MinutesPerDay = 1440;
    public const int MaxNameLength = 80;
    public const int MaxCommitments = 20;
    public const int MaxDesiredBlocks = 10;
    public const int MinQuality = 1;
    public const int MaxQuality = 5;
}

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

public enum DesiredBlockKind
{
    Study,
    Workout,
    Other
}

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
