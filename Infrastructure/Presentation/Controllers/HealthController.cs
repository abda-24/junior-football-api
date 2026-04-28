using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace JuniorFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IInjuryService _injuryService;

    public HealthController(IInjuryService injuryService)
    {
        _injuryService = injuryService;
    }

    [HttpGet("injury-prediction")]
    public async Task<IActionResult> GetRandomPrediction()
    {
        var result = await _injuryService.GetRandomPredictionAsync();
        if (result == null) return NotFound("No advice found in database.");

        return Ok(result);
    }
}