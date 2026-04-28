namespace JuniorFootball.Domain.Entities;

public class PostLike
{
    public string PostId { get; set; } = string.Empty;
    public virtual Post Post { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}