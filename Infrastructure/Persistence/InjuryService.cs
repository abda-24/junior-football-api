using JuniorFootball.Application.DTOs.Health;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace JuniorFootball.Infrastructure.Services;

public class InjuryService : IInjuryService
{
    private readonly ApplicationDbContext _context;

    public InjuryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InjuryPredictionDto?> GetRandomPredictionAsync()
    {
        var predictions = await _context.InjuryPredictions.ToListAsync();

        if (!predictions.Any()) return null;

        var random = new Random();
        var selected = predictions[random.Next(predictions.Count)];

        return new InjuryPredictionDto
        {
            Title = selected.Title,
            Advice = selected.Advice
        };
    }
}