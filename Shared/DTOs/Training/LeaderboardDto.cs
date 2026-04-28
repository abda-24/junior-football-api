namespace JuniorFootball.Application.DTOs.Training;

public class LeaderboardDto
{
    public string UserId { get; set; }
    public string FullName { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public int TotalXP { get; set; }
    public int Rank { get; set; }
}