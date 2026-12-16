using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class BusyInterval
{
    public BusyInterval(BusyKind kind, string label, TimeWindow window)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new DomainValidationException("O tipo do intervalo ocupado não é válido.");
        }

        if (label is null)
        {
            throw new DomainValidationException("O rótulo do intervalo ocupado é obrigatório.");
        }

        var trimmedLabel = label.Trim();
        if (trimmedLabel.Length == 0 || trimmedLabel.Length > SchedulingLimits.MaxLabelLength)
        {
            throw new DomainValidationException(
                $"O rótulo do intervalo ocupado deve conter entre 1 e {SchedulingLimits.MaxLabelLength} caracteres.");
        }

        Kind = kind;
        Label = trimmedLabel;
        Window = window ?? throw new DomainValidationException("A janela do intervalo ocupado é obrigatória.");
    }

    public BusyKind Kind { get; }

    public string Label { get; }

    public TimeWindow Window { get; }
}
