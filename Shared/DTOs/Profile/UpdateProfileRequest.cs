namespace JuniorFootball.Application.DTOs.Profile;

public class UpdateProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Country { get; set; } = string.Empty;
    public int PlayingPosition { get; set; } 

    public double? Height { get; set; }
    public double? Weight { get; set; }
    public string? PreferredFoot { get; set; }
    public string? Team { get; set; }
}