using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Service_Abstraction;
using Shared.DTOs.Ai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace JuniorFootball.Infrastructure.Services;

public class AiReportService : IAiReportService
{
    private readonly ApplicationDbContext _context;
    private readonly IAiIntegrationService _aiIntegrationService;

    public AiReportService(
        ApplicationDbContext context,
        IAiIntegrationService aiIntegrationService)
    {
        _context = context;
        _aiIntegrationService = aiIntegrationService;
    }
    // The linke similarPlayerImageUrl not work
    public async Task<AiAnalysisResponseDto?> ProcessAndSaveVideoAsync(string userId, string videoUrl, string drillType)
    {
        var aiResult = await _aiIntegrationService.AnalyzeVideoFromUrlAsync(videoUrl);
        if (aiResult == null)
            throw new Exception("AI Service failed to analyze the video.");

        int calculatedOverallScore = (aiResult.Skills.Speed + aiResult.Skills.Shooting + aiResult.Skills.Passing + aiResult.Skills.Positioning + aiResult.Skills.Reaction) / 5;

        var aiReport = new AiReport
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            VideoId = null,
            VideoUrl = videoUrl,
            DrillType = drillType,
            OverallScore = calculatedOverallScore,
            PassingScore = aiResult.Skills.Passing,
            ShootingScore = aiResult.Skills.Shooting,
            SpeedScore = aiResult.Skills.Speed,
            PositioningScore = aiResult.Skills.Positioning,
            ReactionScore = aiResult.Skills.Reaction,
            CrossingScore = 0,
            DribblingScore = 0,
            RecommendationsJson = JsonSerializer.Serialize(new List<string> { aiResult.Advice }),
            CreatedAt = DateTime.UtcNow,
            SimilarProPlayerName = "Kylian Mbappé",
            SimilarProPlayerClub = "Real Madrid",
            SimilarProPlayerImageUrl = "https://res.cloudinary.com/dq8fhmmqu/image/upload/v123456/players/mbappe.png"
        };

        _context.AiReports.Add(aiReport);
        await _context.SaveChangesAsync();

        return aiResult;
    }

    public async Task<List<AiReportResponseDto>> GetUserReportsAsync(string userId)
    {
        return await _context.AiReports
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new AiReportResponseDto
            {
                Id = r.Id.ToString(),
                DrillType = r.DrillType,
                OverallScore = r.OverallScore,
                CreatedAt = r.CreatedAt,
                SimilarPlayerName = r.SimilarProPlayerName ?? string.Empty,
                SimilarPlayerClub = r.SimilarProPlayerClub ?? string.Empty,
                SimilarPlayerImageUrl = r.SimilarProPlayerImageUrl ?? string.Empty,
                Recommendations = string.IsNullOrEmpty(r.RecommendationsJson)
                    ? new List<string>()
                    : JsonSerializer.Deserialize<List<string>>(r.RecommendationsJson, (JsonSerializerOptions)null) ?? new List<string>(),
                Skills = new AiSkillsDto
                {
                    Passing = r.PassingScore,
                    Shooting = r.ShootingScore,
                    Speed = r.SpeedScore,
                    Positioning = r.PositioningScore,
                    Reaction = r.ReactionScore
                }
            }).ToListAsync();
    }

    public async Task<AiReportResponseDto?> GetReportDetailsAsync(string reportId)
    {
        if (!Guid.TryParse(reportId, out Guid parsedId)) return null;

        var r = await _context.AiReports.FirstOrDefaultAsync(x => x.Id == parsedId);
        if (r == null) return null;

        return new AiReportResponseDto
        {
            Id = r.Id.ToString(),
            DrillType = r.DrillType,
            OverallScore = r.OverallScore,
            CreatedAt = r.CreatedAt,
            SimilarPlayerName = r.SimilarProPlayerName ?? string.Empty,
            SimilarPlayerClub = r.SimilarProPlayerClub ?? string.Empty,
            SimilarPlayerImageUrl = r.SimilarProPlayerImageUrl ?? string.Empty,
            Recommendations = string.IsNullOrEmpty(r.RecommendationsJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(r.RecommendationsJson, (JsonSerializerOptions)null) ?? new List<string>(),
            Skills = new AiSkillsDto
            {
                Passing = r.PassingScore,
                Shooting = r.ShootingScore,
                Speed = r.SpeedScore,
                Positioning = r.PositioningScore,
                Reaction = r.ReactionScore
            }
        };
    }
}