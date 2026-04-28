using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Drill;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JuniorFootball.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TrainingController : ControllerBase
{
    private readonly ITrainingService _trainingService;

    public TrainingController(ITrainingService trainingService)
    {
        _trainingService = trainingService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetAllSessions()
    {
        var sessions = await _trainingService.GetAllSessionsAsync();
        return Ok(sessions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSessionById(string id)
    {
        var session = await _trainingService.GetSessionByIdAsync(id);
        if (session == null) return NotFound(new { Message = "Session not found" });

        return Ok(session);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var stats = await _trainingService.GetUserDashboardAsync(GetUserId());
        return Ok(stats);
    }

    

    [HttpPost("create")]
    public async Task<IActionResult> CreateSession([FromBody] CreateTrainingSessionRequest request)
    {
        var response = await _trainingService.CreateSessionAsync(request);
        return Ok(response);
    }

    [HttpPost("complete")]
    public async Task<IActionResult> CompleteSession([FromBody] CompleteTrainingRequest request)
    {
        var response = await _trainingService.CompleteSessionAsync(GetUserId(), request);
        if (!response.IsSuccess) return BadRequest(response);

        return Ok(response);
    }
}