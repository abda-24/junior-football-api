using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Training;
using Shared.DTOs.Drill;
using Shared.DTOs.Training;

namespace JuniorFootball.Application.Interfaces.Services;

public interface ITrainingService
{
    Task<IEnumerable<TrainingSessionDto>> GetAllSessionsAsync();
    Task<TrainingSessionDto?> GetSessionByIdAsync(string id);
    Task<BaseResponse> CompleteSessionAsync(string userId, CompleteTrainingRequest request);
    Task<BaseResponse> CreateSessionAsync(CreateTrainingSessionRequest request);
    Task<UserDashboardDto> GetUserDashboardAsync(string userId);
}