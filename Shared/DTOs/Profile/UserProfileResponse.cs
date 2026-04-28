using JuniorFootball.Application.DTOs.Community;

namespace JuniorFootball.Application.DTOs.Profile;

public class UserProfileResponse
{
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Country { get; set; } = string.Empty;
    public string PlayingPosition { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public double? Height { get; set; }
    public double? Weight { get; set; }
    public string? PreferredFoot { get; set; }
    public string? Team { get; set; }
    public int XP { get; set; }

    public int GlobalRank { get; set; }
    public List<UserAchievementDto> Achievements { get; set; } = new();
    public List<PostResponse> Posts { get; set; } = new List<PostResponse>();
}