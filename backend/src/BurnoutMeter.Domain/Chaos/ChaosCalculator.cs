using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Domain.Chaos;

public sealed class ChaosCalculator(ChaosScoringPolicy policy)
{
    private readonly ChaosScoringPolicy _policy =
        policy ?? throw new DomainValidationException("A política de pontuação é obrigatória.");

    public ChaosResult Calculate(ChaosInput input)
    {
        if (input is null)
        {
            throw new DomainValidationException("Os dados de entrada são obrigatórios.");
        }

        var durationScore = LinearScore(
            input.Sleep.DurationMinutes,
            _policy.SleepFullScoreMinutes,
            _policy.SleepZeroScoreMinutes);
        var qualityScore = ((decimal)ChaosLimits.MaxQuality - input.Sleep.Quality)
            / ((decimal)ChaosLimits.MaxQuality - ChaosLimits.MinQuality)
            * 100m;
        var sleepScore = _policy.SleepDurationShare * durationScore
            + _policy.SleepQualityShare * qualityScore;

        var effectiveWorkload = input.Workload.WorkMinutes
            + _policy.CommuteMultiplier * input.Workload.CommuteMinutes;
        var workloadScore = LinearScore(
            effectiveWorkload,
            _policy.WorkloadLowMinutes,
            _policy.WorkloadHighMinutes);

        var commitmentsScore = LinearScore(
            input.TotalCommitmentMinutes,
            0m,
            _policy.CommitmentsHighMinutes);

        var freeMinutesValue = Math.Max(
            0m,
            (decimal)ChaosLimits.MinutesPerDay
                - _policy.ReferenceSleepMinutes
                - _policy.DailyReserveMinutes
                - input.Workload.WorkMinutes
                - input.Workload.CommuteMinutes
                - input.TotalCommitmentMinutes);
        var freeMinutes = decimal.ToInt32(freeMinutesValue);

        decimal pressureScore;
        if (input.TotalDesiredMinutes == 0)
        {
            pressureScore = 0m;
        }
        else if (freeMinutes == 0)
        {
            pressureScore = 100m;
        }
        else
        {
            var pressureRatio = (decimal)input.TotalDesiredMinutes / freeMinutes;
            pressureScore = LinearScore(
                pressureRatio,
                _policy.PressureLowRatio,
                _policy.PressureHighRatio);
        }

        var sleepContribution = sleepScore * _policy.Weights.Sleep;
        var workloadContribution = workloadScore * _policy.Weights.Workload;
        var commitmentsContribution = commitmentsScore * _policy.Weights.Commitments;
        var pressureContribution = pressureScore * _policy.Weights.TimePressure;

        var roundedIndex = Math.Round(
            sleepContribution + workloadContribution + commitmentsContribution + pressureContribution,
            MidpointRounding.AwayFromZero);
        var index = decimal.ToInt32(Math.Clamp(roundedIndex, 0m, 100m));

        var factors = new[]
        {
            new FactorBreakdown(ChaosFactor.Sleep, sleepScore, _policy.Weights.Sleep, sleepContribution),
            new FactorBreakdown(ChaosFactor.Workload, workloadScore, _policy.Weights.Workload, workloadContribution),
            new FactorBreakdown(
                ChaosFactor.Commitments,
                commitmentsScore,
                _policy.Weights.Commitments,
                commitmentsContribution),
            new FactorBreakdown(
                ChaosFactor.TimePressure,
                pressureScore,
                _policy.Weights.TimePressure,
                pressureContribution)
        };

        return new ChaosResult(index, _policy.Bands.Classify(index), factors, freeMinutes);
    }

    private static decimal LinearScore(decimal value, decimal zeroAt, decimal hundredAt)
    {
        var score = (value - zeroAt) / (hundredAt - zeroAt) * 100m;
        return Math.Clamp(score, 0m, 100m);
    }
}
