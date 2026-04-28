using JuniorFootball.Application.DTOs.Health;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IInjuryService
{
    Task<InjuryPredictionDto?> GetRandomPredictionAsync();
}