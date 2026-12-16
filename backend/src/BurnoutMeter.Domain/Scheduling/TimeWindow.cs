using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class TimeWindow : IEquatable<TimeWindow>
{
    public TimeWindow(int startMinute, int endMinute)
    {
        if (startMinute < 0 || startMinute >= endMinute || endMinute > SchedulingLimits.MinutesPerDay)
        {
            throw new DomainValidationException(
                $"A janela deve estar entre 0 e {SchedulingLimits.MinutesPerDay} minutos, com início anterior ao fim.");
        }

        StartMinute = startMinute;
        EndMinute = endMinute;
    }

    public int StartMinute { get; }

    public int EndMinute { get; }

    public int DurationMinutes => EndMinute - StartMinute;

    public bool Overlaps(TimeWindow other)
    {
        if (other is null)
        {
            throw new DomainValidationException("A janela comparada é obrigatória.");
        }

        return StartMinute < other.EndMinute && other.StartMinute < EndMinute;
    }

    public bool Contains(TimeWindow other)
    {
        if (other is null)
        {
            throw new DomainValidationException("A janela comparada é obrigatória.");
        }

        return StartMinute <= other.StartMinute && other.EndMinute <= EndMinute;
    }

    public bool Equals(TimeWindow? other) =>
        other is not null
        && StartMinute == other.StartMinute
        && EndMinute == other.EndMinute;

    public override bool Equals(object? obj) => obj is TimeWindow other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(StartMinute, EndMinute);

    public static bool operator ==(TimeWindow? left, TimeWindow? right) => Equals(left, right);

    public static bool operator !=(TimeWindow? left, TimeWindow? right) => !Equals(left, right);
}
