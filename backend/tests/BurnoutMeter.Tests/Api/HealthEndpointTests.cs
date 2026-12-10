using System.Net;
using System.Net.Http.Json;
using BurnoutMeter.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BurnoutMeter.Tests.Api;

public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealthReturnsHealthyService()
    {
        using var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var health = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.NotNull(health);
        Assert.Equal("Healthy", health!.Status);
        Assert.Equal("burnoutmeter-api", health.Service);
    }
}
