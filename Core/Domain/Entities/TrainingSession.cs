namespace JuniorFootball.Domain.Entities;

public class TrainingSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public int ExpectedDurationMinutes { get; set; } 
    public int RewardXp { get; set; } 
    public string? ThumbnailUrl { get; set; } 

    // العلاقات (التمرينات اللي جوه الجلسة)
    public virtual ICollection<Drill> Drills { get; set; } = new List<Drill>();

    // العلاقات (مين من اللعيبة خلص التدريب ده؟)
    public virtual ICollection<UserTrainingSession> UserSessions { get; set; } = new List<UserTrainingSession>();
}