using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Scheduling;

public sealed class PlacementFacts
{
    public PlacementFacts(
        DayPart dayPart,
        bool inPreferredDayPart,
        int affinityScore,
        int minutesFromWake,
        int minutesToBedtime)
    {
        if (!Enum.IsDefined(dayPart))
        {
            throw new DomainValidationException("O período do dia do posicionamento não é válido.");
        }

        if (affinityScore is < 0 or > 100)
        {
            throw new DomainValidationException("A afinidade deve estar entre 0 e 100.");
        }

        if (minutesFromWake < 0)
        {
            throw new DomainValidationException("Os minutos desde o despertar não podem ser negativos.");
        }

        if (minutesToBedtime < 0)
        {
            throw new DomainValidationException("Os minutos até a hora de dormir não podem ser negativos.");
        }

        DayPart = dayPart;
        InPreferredDayPart = inPreferredDayPart;
        AffinityScore = affinityScore;
        MinutesFromWake = minutesFromWake;
        MinutesToBedtime = minutesToBedtime;
    }

    public DayPart DayPart { get; }

    public bool InPreferredDayPart { get; }

    public int AffinityScore { get; }

    public int MinutesFromWake { get; }

    public int MinutesToBedtime { get; }
}
