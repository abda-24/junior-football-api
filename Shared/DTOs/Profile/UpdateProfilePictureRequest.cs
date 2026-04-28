using Microsoft.AspNetCore.Http;

namespace JuniorFootball.Application.DTOs.Profile;

public class UploadProfilePictureRequest
{
    public IFormFile File { get; set; } = null!;
}