using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Application.Interfaces.Services;
using Service_Abstraction;
using Shared.DTOs.Ai;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace JuniorFootball.Infrastructure.Services;

public class AiIntegrationService : IAiIntegrationService
{
    private readonly HttpClient _httpClient;

    public AiIntegrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromMinutes(10); 
    }

    public async Task<AiAnalysisResponseDto?> AnalyzeVideoFromUrlAsync(string videoUrl)
    {
        string aiApiUrl = "https://ghoneimy-football-analyzer.hf.space/analyze-video-and-recommendation";

        var requestPayload = new { video_url = videoUrl };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(aiApiUrl, requestPayload);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AiAnalysisResponseDto>();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"AI Analysis Error ({response.StatusCode}): {errorContent}");
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to connect to AI Analysis: {ex.Message}");
        }
    }

    public async Task<string?> SendChatMessageAsync(string question)
    {
        string chatUrl = "https://ghoneimy-football-analyzer.hf.space/football-chat";

        var requestPayload = new { question = question };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(chatUrl, requestPayload);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AiChatResponseDto>();
                return result?.Answer;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}