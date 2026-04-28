using System;
using System.Threading.Tasks;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Ai;

namespace JuniorFootball.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillTwinController : ControllerBase
{
    private readonly ISkillTwinService _skillTwinService;

    public SkillTwinController(ISkillTwinService skillTwinService)
    {
        _skillTwinService = skillTwinService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateTwin([FromForm] AddSkillTwinRequest request)
    {
        var response = await _skillTwinService.AddTwinAsync(request);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    [HttpGet("random")]
    public async Task<IActionResult> GetRandomTwin()
    {
        var result = await _skillTwinService.GetRandomTwinAsync();

        if (result == null)
            return NotFound("Player not found");

        return Ok(result);
    }
}