using JuniorFootball.Domain.Common;
using System;

namespace JuniorFootball.Domain.Entities;

public class AiReport : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public Guid? VideoId { get; set; }
    public virtual Video? Video { get; set; }

    public string? VideoUrl { get; set; }

    public string DrillType { get; set; } = string.Empty;

    public int OverallScore { get; set; }

    public int PassingScore { get; set; }
    public int ShootingScore { get; set; }
    public int SpeedScore { get; set; }
    public int PositioningScore { get; set; }
    public int ReactionScore { get; set; }
    public int CrossingScore { get; set; }
    public int DribblingScore { get; set; }

    public string SimilarProPlayerName { get; set; } = string.Empty;
    public string SimilarProPlayerClub { get; set; } = string.Empty;
    public string SimilarProPlayerImageUrl { get; set; } = string.Empty;

    public string RecommendationsJson { get; set; } = "[]";
}