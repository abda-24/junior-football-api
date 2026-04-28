namespace JuniorFootball.Domain.Entities;

public class UserTrainingSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    // اللاعب اللي اتدرب
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    // التدريب اللي لعبه
    public string TrainingSessionId { get; set; } = string.Empty;
    public virtual TrainingSession TrainingSession { get; set; } = null!;

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow; // وقت ما خلص التدريب
    public int EarnedXp { get; set; } // نقاط الـ XP اللي اتحسبتله
}