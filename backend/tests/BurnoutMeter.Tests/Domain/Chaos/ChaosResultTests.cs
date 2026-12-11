using BurnoutMeter.Domain.Chaos;
using BurnoutMeter.Domain.Common;

namespace BurnoutMeter.Tests.Domain.Chaos;

public sealed class ChaosResultTests
{
    [Fact]
    public void FactorBreakdownAcceptsBoundaryValuesWithoutEnforcingContributionFormula()
    {
        var factor = new FactorBreakdown(ChaosFactor.Sleep, 0, 0, 100);
        var otherBoundary = new FactorBreakdown(ChaosFactor.Workload, 100, 1, 0);

        Assert.Equal(0, factor.Score);
        Assert.Equal(0, factor.Weight);
        Assert.Equal(100, factor.Contribution);
        Assert.Equal(100, otherBoundary.Score);
        Assert.Equal(1, otherBoundary.Weight);
        Assert.Equal(0, otherBoundary.Contribution);
    }

    [Fact]
    public void FactorBreakdownRejectsUndefinedFactor()
    {
        Assert.Throws<DomainValidationException>(
            () => new FactorBreakdown((ChaosFactor)99, 0, 0, 0));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void FactorBreakdownRejectsScoreOutsideRange(decimal score)
    {
        Assert.Throws<DomainValidationException>(
            () => new FactorBreakdown(ChaosFactor.Sleep, score, 0, 0));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void FactorBreakdownRejectsWeightOutsideRange(decimal weight)
    {
        Assert.Throws<DomainValidationException>(
            () => new FactorBreakdown(ChaosFactor.Sleep, 0, weight, 0));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void FactorBreakdownRejectsContributionOutsideRange(decimal contribution)
    {
        Assert.Throws<DomainValidationException>(
            () => new FactorBreakdown(ChaosFactor.Sleep, 0, 0, contribution));
    }

    [Fact]
    public void ChaosResultAcceptsValidResultAndBoundaryValues()
    {
        var factors = CreateFactors();

        var result = new ChaosResult(100, ChaosBand.Survival, factors, ChaosLimits.MinutesPerDay);
        var lowerBoundaryResult = new ChaosResult(0, ChaosBand.Calm, CreateFactors(), 0);

        Assert.Equal(100, result.Index);
        Assert.Equal(ChaosBand.Survival, result.Band);
        Assert.Equal(ChaosLimits.MinutesPerDay, result.FreeMinutes);
        Assert.Equal(4, result.Factors.Count);
        Assert.Equal(0, lowerBoundaryResult.Index);
        Assert.Equal(0, lowerBoundaryResult.FreeMinutes);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ChaosResultRejectsIndexOutsideRange(int index)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(index, ChaosBand.Calm, CreateFactors(), 0));
    }

    [Fact]
    public void ChaosResultRejectsUndefinedBand()
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, (ChaosBand)99, CreateFactors(), 0));
    }

    [Fact]
    public void ChaosResultRejectsNullFactors()
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, ChaosBand.Calm, null!, 0));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    public void ChaosResultRejectsFactorListsWithWrongCount(int count)
    {
        var factors = CreateFactors();
        if (count > factors.Count)
        {
            factors.Add(new FactorBreakdown(ChaosFactor.Sleep, 0, 0, 0));
        }
        else
        {
            factors.RemoveAt(factors.Count - 1);
        }

        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, ChaosBand.Calm, factors, 0));
    }

    [Fact]
    public void ChaosResultRejectsDuplicateFactors()
    {
        var factors = CreateFactors();
        factors[3] = new FactorBreakdown(ChaosFactor.Sleep, 0, 0, 0);

        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, ChaosBand.Calm, factors, 0));
    }

    [Fact]
    public void ChaosResultRejectsNullFactorItem()
    {
        var factors = CreateFactors();
        factors[2] = null!;

        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, ChaosBand.Calm, factors, 0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1441)]
    public void ChaosResultRejectsFreeMinutesOutsideRange(int freeMinutes)
    {
        Assert.Throws<DomainValidationException>(
            () => new ChaosResult(0, ChaosBand.Calm, CreateFactors(), freeMinutes));
    }

    [Fact]
    public void ChaosResultCopiesFactorsIntoReadOnlyCollection()
    {
        var factors = CreateFactors();

        var result = new ChaosResult(0, ChaosBand.Calm, factors, 0);
        factors.Clear();

        Assert.Equal(4, result.Factors.Count);
        Assert.Throws<NotSupportedException>(() => ((IList<FactorBreakdown>)result.Factors).Clear());
    }

    private static List<FactorBreakdown> CreateFactors() =>
    [
        new(ChaosFactor.Sleep, 10, 0.25m, 2.5m),
        new(ChaosFactor.Workload, 20, 0.25m, 5m),
        new(ChaosFactor.Commitments, 30, 0.25m, 7.5m),
        new(ChaosFactor.TimePressure, 40, 0.25m, 10m)
    ];
}
