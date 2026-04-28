using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;
using Shared.DTOs.Ai;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JuniorFootball.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IAiIntegrationService _aiIntegrationService;
    private readonly IAiReportService _aiReportService;
    private readonly IFileService _fileService;

    public AiController(
        IAiIntegrationService aiIntegrationService,
        IAiReportService aiReportService,
        IFileService fileService)
    {
        _aiIntegrationService = aiIntegrationService;
        _aiReportService = aiReportService;
        _fileService = fileService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpPost("upload-video")]
    public async Task<IActionResult> UploadVideo(IFormFile file)
    {
        try
        {
            var videoUrl = await _fileService.UploadVideoAsync(file);

            if (string.IsNullOrEmpty(videoUrl))
            {
                return BadRequest(new { Message = "Failed to upload video." });
            }

            return Ok(new { VideoUrl = videoUrl });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeVideo([FromBody] AnalyzeDrillRequest request)
    {
        if (string.IsNullOrEmpty(request.VideoUrl) || string.IsNullOrEmpty(request.DrillType))
        {
            return BadRequest(new { Message = "Video URL and Drill Type are required." });
        }

        try
        {
            var aiResult = await _aiReportService.ProcessAndSaveVideoAsync(
                GetUserId(),
                request.VideoUrl,
                request.DrillType
            );

            if (aiResult == null)
            {
                return BadRequest(new { Message = "Failed to analyze video. Please try again later." });
            }

            return Ok(new { Message = "Video analyzed and saved successfully", Data = aiResult });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("chat")]
    public async Task<IActionResult> ChatWithAi([FromBody] AiChatRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { Message = "Question cannot be empty." });
        }

        var answer = await _aiIntegrationService.SendChatMessageAsync(request.Question);

        if (string.IsNullOrEmpty(answer))
        {
            return StatusCode(500, new { Message = "Failed to get response from AI Chat." });
        }

        return Ok(new { Answer = answer });
    }

    [HttpGet("reports")]
    public async Task<IActionResult> GetMyAiReports()
    {
        var reports = await _aiReportService.GetUserReportsAsync(GetUserId());
        return Ok(reports);
    }

    [HttpGet("reports/{id}")]
    public async Task<IActionResult> GetAiReportDetails(string id)
    {
        var report = await _aiReportService.GetReportDetailsAsync(id);
        if (report == null) return NotFound(new { Message = "Report not found" });

        return Ok(report);
    }
}