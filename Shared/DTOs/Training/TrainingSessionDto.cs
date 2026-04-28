namespace JuniorFootball.Application.DTOs.Training;

public class TrainingSessionDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ExpectedDurationMinutes { get; set; }
    public int RewardXp { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsCompleted { get; set; } // ضيف ده عشان السيرفس تشوفه
    public List<DrillDto> Drills { get; set; } = new List<DrillDto>();
}