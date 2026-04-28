using AutoMapper;
using AutoMapper.QueryableExtensions;
using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Domain.Enums;
using JuniorFootball.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Cmp;
using Shared.DTOs.Drill;
using Shared.DTOs.Training;

namespace JuniorFootball.Infrastructure.Services;

public class TrainingService : ITrainingService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public TrainingService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMapper mapper,
        INotificationService notificationService)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
        _notificationService = notificationService;
        
    }

    public async Task<IEnumerable<TrainingSessionDto>> GetAllSessionsAsync()
    {
        return await _context.TrainingSessions
            .AsNoTracking()
            .ProjectTo<TrainingSessionDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
      

            //.ToListAsync();
    }

    public async Task<TrainingSessionDto?> GetSessionByIdAsync(string id)
    {
        var session = await _context.TrainingSessions
            .AsNoTracking()
            .Include(ts => ts.Drills)
            .FirstOrDefaultAsync(ts => ts.Id == id);

        return _mapper.Map<TrainingSessionDto>(session);
    }

    public async Task<BaseResponse> CreateSessionAsync(CreateTrainingSessionRequest request)
    {
        var session = _mapper.Map<TrainingSession>(request);
        _context.TrainingSessions.Add(session);
        await _context.SaveChangesAsync();
        return new BaseResponse { IsSuccess = true, Message = "Session created successfully!" };
    }

    public async Task<BaseResponse> CompleteSessionAsync(string userId, CompleteTrainingRequest request)
    {
        var session = await _context.TrainingSessions.FindAsync(request.TrainingSessionId);
        if (session == null) return new BaseResponse { IsSuccess = false, Message = "Training session not found" };

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return new BaseResponse { IsSuccess = false, Message = "User not found" };

        var userSession = new UserTrainingSession
        {
            UserId = userId,
            TrainingSessionId = session.Id,
            EarnedXp = session.RewardXp,
            CompletedAt = DateTime.UtcNow
        };

        _context.UserTrainingSessions.Add(userSession);
        user.XP += session.RewardXp;

        await CheckAndAssignAchievements(user.Id, user.XP);

        await _context.SaveChangesAsync();

        return new BaseResponse
        {
            IsSuccess = true,
            Message = $"Session completed! You earned {session.RewardXp} XP."
        };
    }

    public async Task<UserDashboardDto> GetUserDashboardAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        var endOfWeek = startOfWeek.AddDays(7);

        var weeklySessions = await _context.UserTrainingSessions
            .Where(uts => uts.UserId == userId && uts.CompletedAt >= startOfWeek && uts.CompletedAt < endOfWeek)
            .ToListAsync();

        var weeklyActivity = new List<WeeklyActivityDto>();
        for (int i = 0; i < 7; i++)
        {
            var date = startOfWeek.AddDays(i);
            weeklyActivity.Add(new WeeklyActivityDto
            {
                DayName = date.ToString("ddd"),
                XpEarned = weeklySessions.Where(s => s.CompletedAt.Date == date).Sum(s => s.EarnedXp)
            });
        }

        return new UserDashboardDto
        {
            TotalXp = user.XP,
            TotalSessionsCount = await _context.UserTrainingSessions.CountAsync(uts => uts.UserId == userId),
            WeeklyProgress = weeklyActivity
        };
    }

    private async Task CheckAndAssignAchievements(string userId, int currentTotalXp)
    {
        var earnedIds = await _context.UserAchievements
            .Where(ua => ua.UserId == userId)
            .Select(ua => ua.AchievementId)
            .ToListAsync();

        var newAchievements = await _context.Achievements
            .Where(a => !earnedIds.Contains(a.Id) && currentTotalXp >= a.RequiredXp)
            .ToListAsync();

        foreach (var achievement in newAchievements)
        {
            _context.UserAchievements.Add(new UserAchievement
            {
                UserId = userId,
                AchievementId = achievement.Id,
                EarnedAt = DateTime.UtcNow
            });

            // إرسال الإشعار هنا لما اللاعب يكسب الإنجاز الجديد
            await _notificationService.SendNotificationAsync(
                userId,
                $"Congratulations! You've unlocked a new achievement: {achievement.Title} 🏆",
                NotificationType.Achievement,
                achievement.Id);
        }
    }
}