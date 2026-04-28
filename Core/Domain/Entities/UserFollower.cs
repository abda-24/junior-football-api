namespace JuniorFootball.Domain.Entities;

public class UserFollower
{
    public string ObserverId { get; set; } = string.Empty;
    public virtual ApplicationUser Observer { get; set; } = null!;

    public string TargetId { get; set; } = string.Empty;
    public virtual ApplicationUser Target { get; set; } = null!;

    public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
}