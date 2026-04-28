using Microsoft.AspNetCore.Http;

namespace JuniorFootball.Application.DTOs.Community;

public class CreatePostRequest
{
    public string Content { get; set; } = string.Empty;
    public IFormFile? File { get; set; }
}