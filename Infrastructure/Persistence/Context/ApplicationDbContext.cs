using Domain.Entities;
using JuniorFootball.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace JuniorFootball.Infrastructure.Persistence.Context;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Video> Videos => Set<Video>();
    public DbSet<AiReport> AiReports => Set<AiReport>();
    public DbSet<UserWeeklyPlan> UserWeeklyPlans { get; set; }
    public DbSet<InjuryPrediction> InjuryPredictions { get; set; }
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<TwinMedia> TwinMedia { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<PostLike> PostLikes { get; set; }
    public DbSet<TwinPlayer> TwinPlayers { get; set; }
    public DbSet<TwinMedia> TwinMedias { get; set; }
    public DbSet<UserFollower> UserFollowers { get; set; }
    public DbSet<TrainingSession> TrainingSessions { get; set; }
    public DbSet<Drill> Drills { get; set; }
    public DbSet<UserTrainingSession> UserTrainingSessions { get; set; }
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<UserAchievement> UserAchievements { get; set; }
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AiRecommendation> AiRecommendations { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); 

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}