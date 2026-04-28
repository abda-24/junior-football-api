using JuniorFootball.Application.DTOs.Profile;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JuniorFootball.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserProfileController : ControllerBase
{
    private readonly IUserProfileService _userProfileService;

    public UserProfileController(
        IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? string.Empty;
    }

    // =====================================
    // Get My Profile
    // =====================================
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var profile =
            await _userProfileService
            .GetProfileAsync(GetUserId());

        if (profile == null)
        {
            return NotFound(new
            {
                Message = "User not found"
            });
        }

        return Ok(profile);
    }

    // =====================================
    // Get User By Id
    // =====================================
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserProfileById(
        string userId)
    {
        var profile =
            await _userProfileService
            .GetUserProfileByIdAsync(userId);

        if (profile == null)
        {
            return NotFound(new
            {
                Message = "User not found"
            });
        }

        return Ok(profile);
    }

    // =====================================
    // Update Profile Data
    // =====================================
    [HttpPut]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request)
    {
        var response =
            await _userProfileService
            .UpdateProfileAsync(
                GetUserId(),
                request);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    // =====================================
    // Change Password
    // =====================================
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request)
    {
        var response =
            await _userProfileService
            .ChangePasswordAsync(
                GetUserId(),
                request);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    // =====================================
    // Upload Profile Picture
    // =====================================
    [HttpPost("upload-picture")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProfilePicture(
        [FromForm] UploadProfilePictureRequest request)
    {
        if (request.File == null ||
            request.File.Length == 0)
        {
            return BadRequest(new
            {
                Message = "Image file is required"
            });
        }

        var response =
            await _userProfileService
            .UpdateProfilePictureAsync(
                GetUserId(),
                request.File);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }
}