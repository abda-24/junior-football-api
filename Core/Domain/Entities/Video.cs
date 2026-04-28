using JuniorFootball.Domain.Common;
using JuniorFootball.Domain.Enums;

namespace JuniorFootball.Domain.Entities;

public class Video : BaseEntity
{
    public string VideoUrl { get; set; } = string.Empty;
    public VideoStatus Status { get; set; } = VideoStatus.Processing;

    // Foreign Key to User
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    // One-to-One Relation with AiReport
    public virtual AiReport? AiReport { get; set; }
}