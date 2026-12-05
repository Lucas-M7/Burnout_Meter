using System.Reflection;
using BurnoutMeter.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BurnoutMeter.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> Get()
    {
        var version = Assembly
            .GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? "unknown";

        return Ok(new HealthResponse(
            "Healthy",
            "burnoutmeter-api",
            version,
            DateTimeOffset.UtcNow));
    }
}
