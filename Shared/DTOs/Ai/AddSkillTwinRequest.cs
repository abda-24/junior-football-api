using Microsoft.AspNetCore.Http;

namespace Shared.DTOs.Ai;

public class AddSkillTwinRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public IFormFile? ImageFile { get; set; }
    public IFormFile VideoFile { get; set; } = null!;
}