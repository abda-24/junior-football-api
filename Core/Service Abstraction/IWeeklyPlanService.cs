using JuniorFootball.Application.DTOs.Training;
using Shared.DTOs.Training;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IWeeklyPlanService
{
    Task<List<WeeklyPlanResponseDto>> GetWeeklyPlanAsync(string userId);

    Task<WeeklyPlanResponseDto> GetTodayPlanAsync(string userId);

    Task GenerateWeeklyPlanAsync(string userId, string level);
}