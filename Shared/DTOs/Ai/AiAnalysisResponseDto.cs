using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Ai
{
    public class AiAnalysisResponseDto
    {
        public AiSkillsDto Skills { get; set; } = new();
        public string Advice { get; set; } = string.Empty;
    }
}
