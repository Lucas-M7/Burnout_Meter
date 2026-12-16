using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class ScheduleResult
{
    public ScheduleResult(
        IReadOnlyList<ScheduledBlock> scheduled,
        IReadOnlyList<UnscheduledBlock> unscheduled,
        IReadOnlyList<TimeWindow> remainingFreeWindows,
        ScheduleSummary summary)
    {
        EnsureListsAreNotNull(scheduled, unscheduled, remainingFreeWindows);

        var scheduledCopy = CopyScheduled(scheduled);
        var unscheduledCopy = CopyUnscheduled(unscheduled);
        var remainingFreeWindowsCopy = CopyRemainingFreeWindows(remainingFreeWindows);

        EnsureOrderedAndNonOverlapping(
            scheduledCopy.Select(block => block.Window).ToArray(),
            "Os blocos agendados");
        EnsureOrderedAndNonOverlapping(remainingFreeWindowsCopy, "As janelas livres restantes");
        EnsureBlockIdsAreUnique(scheduledCopy, unscheduledCopy);

        Scheduled = Array.AsReadOnly(scheduledCopy);
        Unscheduled = Array.AsReadOnly(unscheduledCopy);
        RemainingFreeWindows = Array.AsReadOnly(remainingFreeWindowsCopy);
        Summary = summary ?? throw new DomainValidationException("O resumo da agenda é obrigatório.");
    }

    public IReadOnlyList<ScheduledBlock> Scheduled { get; }

    public IReadOnlyList<UnscheduledBlock> Unscheduled { get; }

    public IReadOnlyList<TimeWindow> RemainingFreeWindows { get; }

    public ScheduleSummary Summary { get; }

    private static void EnsureListsAreNotNull(
        IReadOnlyList<ScheduledBlock> scheduled,
        IReadOnlyList<UnscheduledBlock> unscheduled,
        IReadOnlyList<TimeWindow> remainingFreeWindows)
    {
        if (scheduled is null)
        {
            throw new DomainValidationException("A lista de blocos agendados não pode ser nula.");
        }

        if (unscheduled is null)
        {
            throw new DomainValidationException("A lista de blocos não agendados não pode ser nula.");
        }

        if (remainingFreeWindows is null)
        {
            throw new DomainValidationException("A lista de janelas livres restantes não pode ser nula.");
        }
    }

    private static ScheduledBlock[] CopyScheduled(IReadOnlyList<ScheduledBlock> scheduled)
    {
        var scheduledCopy = new ScheduledBlock[scheduled.Count];
        for (var index = 0; index < scheduled.Count; index++)
        {
            scheduledCopy[index] = scheduled[index]
                ?? throw new DomainValidationException("A lista de blocos agendados não pode conter itens nulos.");
        }

        return scheduledCopy;
    }

    private static UnscheduledBlock[] CopyUnscheduled(IReadOnlyList<UnscheduledBlock> unscheduled)
    {
        var unscheduledCopy = new UnscheduledBlock[unscheduled.Count];
        for (var index = 0; index < unscheduled.Count; index++)
        {
            unscheduledCopy[index] = unscheduled[index]
                ?? throw new DomainValidationException("A lista de blocos não agendados não pode conter itens nulos.");
        }

        return unscheduledCopy;
    }

    private static TimeWindow[] CopyRemainingFreeWindows(IReadOnlyList<TimeWindow> remainingFreeWindows)
    {
        var remainingFreeWindowsCopy = new TimeWindow[remainingFreeWindows.Count];
        for (var index = 0; index < remainingFreeWindows.Count; index++)
        {
            remainingFreeWindowsCopy[index] = remainingFreeWindows[index]
                ?? throw new DomainValidationException("A lista de janelas livres não pode conter itens nulos.");
        }

        return remainingFreeWindowsCopy;
    }

    private static void EnsureOrderedAndNonOverlapping(TimeWindow[] windows, string description)
    {
        for (var index = 1; index < windows.Length; index++)
        {
            var previousWindow = windows[index - 1];
            var currentWindow = windows[index];
            if (previousWindow.StartMinute > currentWindow.StartMinute || previousWindow.Overlaps(currentWindow))
            {
                throw new DomainValidationException(
                    $"{description} devem estar ordenados por início e não podem se sobrepor.");
            }
        }
    }

    private static void EnsureBlockIdsAreUnique(
        ScheduledBlock[] scheduled,
        UnscheduledBlock[] unscheduled)
    {
        var blockIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var block in scheduled)
        {
            if (!blockIds.Add(block.BlockId))
            {
                throw new DomainValidationException("Os identificadores dos blocos do resultado devem ser únicos.");
            }
        }

        foreach (var block in unscheduled)
        {
            if (!blockIds.Add(block.BlockId))
            {
                throw new DomainValidationException("Os identificadores dos blocos do resultado devem ser únicos.");
            }
        }
    }
}
