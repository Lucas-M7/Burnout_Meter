using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class ScheduleRequest
{
    public ScheduleRequest(
        TimeWindow awakeWindow,
        IReadOnlyList<BusyInterval> busy,
        IReadOnlyList<SchedulableBlock> blocks)
    {
        AwakeWindow = awakeWindow ?? throw new DomainValidationException("A janela de acordado é obrigatória.");
        if (AwakeWindow.DurationMinutes < SchedulingLimits.MinAwakeMinutes)
        {
            throw new DomainValidationException(
                $"A janela de acordado deve ter pelo menos {SchedulingLimits.MinAwakeMinutes} minutos.");
        }

        if (busy is null)
        {
            throw new DomainValidationException("A lista de intervalos ocupados não pode ser nula.");
        }

        if (blocks is null)
        {
            throw new DomainValidationException("A lista de blocos não pode ser nula.");
        }

        if (busy.Count > SchedulingLimits.MaxBusyIntervals)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {SchedulingLimits.MaxBusyIntervals} intervalos ocupados.");
        }

        if (blocks.Count > SchedulingLimits.MaxBlocks)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {SchedulingLimits.MaxBlocks} blocos.");
        }

        var busyCopy = new BusyInterval[busy.Count];
        for (var index = 0; index < busy.Count; index++)
        {
            busyCopy[index] = busy[index]
                ?? throw new DomainValidationException("A lista de intervalos ocupados não pode conter itens nulos.");

            if (!AwakeWindow.Contains(busyCopy[index].Window))
            {
                throw new DomainValidationException(
                    "Todos os intervalos ocupados devem estar contidos na janela de acordado.");
            }
        }

        for (var firstIndex = 0; firstIndex < busyCopy.Length; firstIndex++)
        {
            for (var secondIndex = firstIndex + 1; secondIndex < busyCopy.Length; secondIndex++)
            {
                if (busyCopy[firstIndex].Window.Overlaps(busyCopy[secondIndex].Window))
                {
                    throw new DomainValidationException("Os intervalos ocupados não podem se sobrepor.");
                }
            }
        }

        var blocksCopy = new SchedulableBlock[blocks.Count];
        var blockIds = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < blocks.Count; index++)
        {
            blocksCopy[index] = blocks[index]
                ?? throw new DomainValidationException("A lista de blocos não pode conter itens nulos.");

            if (!blockIds.Add(blocksCopy[index].Id))
            {
                throw new DomainValidationException("Os identificadores dos blocos devem ser únicos.");
            }
        }

        Busy = Array.AsReadOnly(busyCopy);
        Blocks = Array.AsReadOnly(blocksCopy);
    }

    public TimeWindow AwakeWindow { get; }

    public IReadOnlyList<BusyInterval> Busy { get; }

    public IReadOnlyList<SchedulableBlock> Blocks { get; }
}
