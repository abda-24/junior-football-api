using JuniorFootball.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace JuniorFootball.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    // Basic Auth Info
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Country { get; set; } = string.Empty;
    public PlayingPosition PlayingPosition { get; set; }
    public string? ProfilePictureUrl { get; set; }

    // Player Profile Details (From Figma UI)
    public double? Height { get; set; }
    public double? Weight { get; set; }
    public string? PreferredFoot { get; set; }
    public string? Team { get; set; }
    public int XP { get; set; } = 0;
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }


    // Navigation Properties (Relations)
    // Navigation Properties (Relations)
    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public virtual ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
    public virtual ICollection<UserFollower> Followers { get; set; } = new List<UserFollower>();
    public virtual ICollection<UserFollower> Followings { get; set; } = new List<UserFollower>();
    public virtual ICollection<UserTrainingSession> TrainingSessions { get; set; } = new List<UserTrainingSession>();
    public ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

}