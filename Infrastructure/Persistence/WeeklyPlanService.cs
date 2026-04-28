using Domain.Entities;
using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities; // تأكد إن الـ Entity هنا فعلاً
using JuniorFootball.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Training;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JuniorFootball.Infrastructure.Services;

public class WeeklyPlanService : IWeeklyPlanService
{
    private readonly ApplicationDbContext _context;

    public WeeklyPlanService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WeeklyPlanResponseDto>> GetWeeklyPlanAsync(string userId)
    {
        var plans = await _context.UserWeeklyPlans
            .Include(x => x.TrainingSession)
            .ThenInclude(x => x.Drills)
            .Where(x => x.UserId == userId)
            .ToListAsync();

        return Enum.GetValues(typeof(DayOfWeek))
            .Cast<DayOfWeek>()
            .Select(day => new WeeklyPlanResponseDto
            {
                DayName = day.ToString(),
                IsToday = DateTime.Now.DayOfWeek == day,
                Sessions = plans.Where(p => p.Day == day)
                                .Select(p => new TrainingSessionDto
                                {
                                    Id = p.TrainingSessionId.ToString(),
                                    Title = p.TrainingSession?.Title ?? "Unknown",
                                    Description = p.TrainingSession?.Description ?? string.Empty,
                                    ExpectedDurationMinutes = p.TrainingSession?.ExpectedDurationMinutes ?? 0,
                                    RewardXp = p.TrainingSession?.RewardXp ?? 0,
                                    ThumbnailUrl = p.TrainingSession?.ThumbnailUrl,
                                    IsCompleted = p.IsCompleted,
                                    Drills = p.TrainingSession?.Drills.Select(d => new DrillDto
                                    {
                                        Title = d.Title,
                                        Description = d.Description,
                                        VideoUrl = d.VideoUrl
                                    }).ToList() ?? new List<DrillDto>()
                                }).ToList()
            }).ToList();
    }

    public async Task<WeeklyPlanResponseDto> GetTodayPlanAsync(string userId)
    {
        var plans = await GetWeeklyPlanAsync(userId);
        var todayName = DateTime.Now.DayOfWeek.ToString();

        return plans.FirstOrDefault(x => x.IsToday)
               ?? new WeeklyPlanResponseDto { DayName = todayName, IsToday = true };
    }

    public async Task GenerateWeeklyPlanAsync(string userId, string level)
    {
        try
        {
            var sessions = await _context.TrainingSessions.Take(5).ToListAsync();
            if (!sessions.Any()) return;

            var daysToTrain = new[] { DayOfWeek.Saturday, DayOfWeek.Monday, DayOfWeek.Wednesday };
            var random = new Random();

            foreach (var day in daysToTrain)
            {
                var randomSession = sessions[random.Next(sessions.Count)];

                var newPlan = new UserWeeklyPlan
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Day = day,
                    TrainingSessionId = randomSession.Id,
                    IsCompleted = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.UserWeeklyPlans.Add(newPlan);
            }
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new Exception($"Database Error: {ex.InnerException?.Message ?? ex.Message}");
        }
    }
}