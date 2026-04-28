using JuniorFootball.Domain.Entities;

public class UserAchievement
{
    public string UserId { get; set; }
    public string AchievementId { get; set; }
    public DateTime EarnedAt { get; set; }

    public ApplicationUser User { get; set; }
    public Achievement Achievement { get; set; }
}