using System;

namespace JuniorFootball.Domain.Entities;

public class AiRecommendation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AiReportId { get; set; } = string.Empty;
    public AiReport AiReport { get; set; } = null!;
    public string RecommendationText { get; set; } = string.Empty;
}