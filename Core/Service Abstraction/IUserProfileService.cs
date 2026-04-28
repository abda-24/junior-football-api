using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Profile;
using Microsoft.AspNetCore.Http;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IUserProfileService
{
    Task<UserProfileResponse?> GetProfileAsync(string userId);

    Task<BaseResponse> UpdateProfileAsync(
        string userId,
        UpdateProfileRequest request);

    Task<BaseResponse> ChangePasswordAsync(
        string userId,
        ChangePasswordRequest request);

    Task<BaseResponse> UpdateProfilePictureAsync(
        string userId,
        IFormFile file);

    Task<UserProfileResponse?> GetUserProfileByIdAsync(string userId);
}