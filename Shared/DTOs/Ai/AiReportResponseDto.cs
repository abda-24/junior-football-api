using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Ai
{
    public class AiReportResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string DrillType { get; set; } = string.Empty;
        public int OverallScore { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<string>? Recommendations { get; set; }
        public AiSkillsDto? Skills { get; set; }

        public string? SimilarPlayerName { get; set; }
        public string? SimilarPlayerClub { get; set; }
        public string? SimilarPlayerImageUrl { get; set; }
    }
}
