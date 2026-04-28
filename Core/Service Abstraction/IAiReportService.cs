using JuniorFootball.Application.DTOs.Training;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Ai;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IAiReportService
{
    Task<AiAnalysisResponseDto?> ProcessAndSaveVideoAsync(string userId, string videoUrl, string drillType);
    Task<List<AiReportResponseDto>> GetUserReportsAsync(string userId);
    Task<AiReportResponseDto?> GetReportDetailsAsync(string reportId);
}