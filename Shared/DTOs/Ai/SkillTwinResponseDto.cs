namespace Shared.DTOs.Ai;

public class SkillTwinResponseDto
{
    public Guid Id { get; set; }
    public string TwinPlayerName { get; set; } = string.Empty;
    public string TwinProfileImageUrl { get; set; } = string.Empty;
    public string MatchDescription { get; set; } = string.Empty;

    public int MatchPercentage { get; set; }

    public List<TwinMediaDto> MediaGallery { get; set; } = new();
}