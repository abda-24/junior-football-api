using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JuniorFootball.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // لازم اليوزر يكون عامل لوجين عشان يرفع ملفات
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { IsSuccess = false, Message = "No file uploaded." });

        var url = await _fileService.UploadImageAsync(file);

        if (string.IsNullOrEmpty(url))
            return BadRequest(new { IsSuccess = false, Message = "Failed to save image on server." });

        var fullUrl = $"{Request.Scheme}://{Request.Host}{url}";

        return Ok(new { IsSuccess = true, Message = "Image saved successfully", Url = fullUrl });
    }

    [HttpPost("upload-video")]
    public async Task<IActionResult> UploadVideo(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { IsSuccess = false, Message = "No file uploaded." });

        var url = await _fileService.UploadVideoAsync(file);

        if (string.IsNullOrEmpty(url))
            return BadRequest(new { IsSuccess = false, Message = "Failed to save video on server." });

        var fullUrl = $"{Request.Scheme}://{Request.Host}{url}";

        return Ok(new { IsSuccess = true, Message = "Video saved successfully", Url = fullUrl });
    }
}