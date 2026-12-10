using BurnoutMeter.Application;
using BurnoutMeter.Domain;

namespace BurnoutMeter.Tests.Architecture;

public sealed class LayerDependencyTests
{
    [Fact]
    public void DomainDoesNotReferenceAnyBurnoutMeterAssembly()
    {
        var domainAssembly = typeof(DomainAssemblyMarker).Assembly;

        Assert.DoesNotContain(
            domainAssembly.GetReferencedAssemblies(),
            assembly => assembly.Name?.StartsWith("BurnoutMeter.", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void ApplicationDoesNotReferenceInfrastructureOrApi()
    {
        var applicationAssembly = typeof(ApplicationAssemblyMarker).Assembly;

        Assert.DoesNotContain(
            applicationAssembly.GetReferencedAssemblies(),
            assembly => assembly.Name is "BurnoutMeter.Infrastructure" or "BurnoutMeter.Api");
    }

    [Fact]
    public void InfrastructureDoesNotReferenceApi()
    {
        var infrastructureAssembly = typeof(BurnoutMeter.Infrastructure.DependencyInjection).Assembly;

        Assert.DoesNotContain(
            infrastructureAssembly.GetReferencedAssemblies(),
            assembly => assembly.Name == "BurnoutMeter.Api");
    }
}
