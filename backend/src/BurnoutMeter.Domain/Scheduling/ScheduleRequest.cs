using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class ScheduleRequest
{
    public ScheduleRequest(
        TimeWindow awakeWindow,
        IReadOnlyList<BusyInterval> busy,
        IReadOnlyList<SchedulableBlock> blocks)
    {
        AwakeWindow = EnsureAwakeWindow(awakeWindow);
        EnsureListsAreNotNull(busy, blocks);
        EnsureBusyCount(busy);
        EnsureBlockCount(blocks);

        var busyCopy = CopyBusy(busy);
        EnsureBusyAreContained(AwakeWindow, busyCopy);
        EnsureBusyDoNotOverlap(busyCopy);
        var blocksCopy = CopyBlocks(blocks);

        Busy = Array.AsReadOnly(busyCopy);
        Blocks = Array.AsReadOnly(blocksCopy);
    }

    public TimeWindow AwakeWindow { get; }

    public IReadOnlyList<BusyInterval> Busy { get; }

    public IReadOnlyList<SchedulableBlock> Blocks { get; }

    private static TimeWindow EnsureAwakeWindow(TimeWindow awakeWindow)
    {
        var validatedWindow = awakeWindow
            ?? throw new DomainValidationException("A janela de acordado é obrigatória.");

        if (validatedWindow.DurationMinutes < SchedulingLimits.MinAwakeMinutes)
        {
            throw new DomainValidationException(
                $"A janela de acordado deve ter pelo menos {SchedulingLimits.MinAwakeMinutes} minutos.");
        }

        return validatedWindow;
    }

    private static void EnsureListsAreNotNull(
        IReadOnlyList<BusyInterval> busy,
        IReadOnlyList<SchedulableBlock> blocks)
    {
        if (busy is null)
        {
            throw new DomainValidationException("A lista de intervalos ocupados não pode ser nula.");
        }

        if (blocks is null)
        {
            throw new DomainValidationException("A lista de blocos não pode ser nula.");
        }
    }

    private static void EnsureBusyCount(IReadOnlyList<BusyInterval> busy)
    {
        if (busy.Count > SchedulingLimits.MaxBusyIntervals)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {SchedulingLimits.MaxBusyIntervals} intervalos ocupados.");
        }
    }

    private static void EnsureBlockCount(IReadOnlyList<SchedulableBlock> blocks)
    {
        if (blocks.Count > SchedulingLimits.MaxBlocks)
        {
            throw new DomainValidationException(
                $"A lista pode conter no máximo {SchedulingLimits.MaxBlocks} blocos.");
        }
    }

    private static BusyInterval[] CopyBusy(IReadOnlyList<BusyInterval> busy)
    {
        var busyCopy = new BusyInterval[busy.Count];
        for (var index = 0; index < busy.Count; index++)
        {
            busyCopy[index] = busy[index]
                ?? throw new DomainValidationException("A lista de intervalos ocupados não pode conter itens nulos.");
        }

        return busyCopy;
    }

    private static void EnsureBusyAreContained(TimeWindow awakeWindow, BusyInterval[] busy)
    {
        foreach (var interval in busy)
        {
            if (!awakeWindow.Contains(interval.Window))
            {
                throw new DomainValidationException(
                    "Todos os intervalos ocupados devem estar contidos na janela de acordado.");
            }
        }
    }

    private static void EnsureBusyDoNotOverlap(BusyInterval[] busy)
    {
        for (var firstIndex = 0; firstIndex < busy.Length; firstIndex++)
        {
            for (var secondIndex = firstIndex + 1; secondIndex < busy.Length; secondIndex++)
            {
                if (busy[firstIndex].Window.Overlaps(busy[secondIndex].Window))
                {
                    throw new DomainValidationException("Os intervalos ocupados não podem se sobrepor.");
                }
            }
        }
    }

    private static SchedulableBlock[] CopyBlocks(IReadOnlyList<SchedulableBlock> blocks)
    {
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

        return blocksCopy;
    }
}
