using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Training;
using System.Security.Claims;

namespace JuniorFootball.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WeeklyPlanController : ControllerBase
{
    private readonly IWeeklyPlanService _weeklyPlanService;

    public WeeklyPlanController(IWeeklyPlanService weeklyPlanService)
    {
        _weeklyPlanService = weeklyPlanService;
    }

    // GET: api/WeeklyPlan/full-plan
    [HttpGet("full-plan")]
    public async Task<ActionResult<List<WeeklyPlanResponseDto>>> GetFullWeeklyPlan()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var plan = await _weeklyPlanService.GetWeeklyPlanAsync(userId);
        return Ok(plan);
    }

    // GET: api/WeeklyPlan/today
    [HttpGet("today")]
    public async Task<ActionResult<WeeklyPlanResponseDto>> GetTodayPlan()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var plan = await _weeklyPlanService.GetTodayPlanAsync(userId);
        return Ok(plan);
    }

    // POST: api/WeeklyPlan/generate
    [HttpPost("generate")]
    public async Task<IActionResult> GeneratePlan([FromQuery] string level = "Beginner")
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        await _weeklyPlanService.GenerateWeeklyPlanAsync(userId, level);
        return Ok(new
        {
            isSuccess = true,
            message = "Weekly training plan has been generated for you!"
        });
    }
}