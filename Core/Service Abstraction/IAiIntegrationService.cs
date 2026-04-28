using Shared.DTOs.Ai;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service_Abstraction
{
    public interface IAiIntegrationService
    {
        Task<AiAnalysisResponseDto?> AnalyzeVideoFromUrlAsync(string videoUrl);
        Task<string?> SendChatMessageAsync(string question);
    }
}
