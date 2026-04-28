using AutoMapper;
using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Community;
using JuniorFootball.Application.DTOs.Profile;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JuniorFootball.Application.Services;

public class UserProfileService : IUserProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public UserProfileService(
        UserManager<ApplicationUser> userManager,
        IMapper mapper,
        IWebHostEnvironment env)
    {
        _userManager = userManager;
        _mapper = mapper;
        _env = env;
    }

    public async Task<UserProfileResponse?> GetProfileAsync(string userId)
    {
        var user = await _userManager.Users
            .Include(u => u.UserAchievements)
                .ThenInclude(x => x.Achievement)
            .Include(u => u.Posts)
                .ThenInclude(x => x.Likes)
            .Include(u => u.Posts)
                .ThenInclude(x => x.Comments)
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
            return null;

        var rank =
            await _userManager.Users.CountAsync(x => x.XP > user.XP) + 1;

        var response = _mapper.Map<UserProfileResponse>(user);

        response.GlobalRank = rank;

        response.Achievements =
            user.UserAchievements.Select(x => new UserAchievementDto
            {
                Title = x.Achievement.Title,
                Description = x.Achievement.Description,
                IconUrl = x.Achievement.IconUrl,
                EarnedAt = x.EarnedAt
            }).ToList();

        response.Posts =
            user.Posts.Select(p => new PostResponse
            {
                Id = p.Id,
                Content = p.Content,
                MediaUrl = p.MediaUrl,
                CreatedAt = p.CreatedAt,
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count,
                UserId = user.Id,
                UserFullName = user.FullName,
                UserProfilePicture = user.ProfilePictureUrl
            })
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        return response;
    }

    public async Task<UserProfileResponse?> GetUserProfileByIdAsync(string userId)
    {
        return await GetProfileAsync(userId);
    }

    public async Task<BaseResponse> UpdateProfileAsync(
        string userId,
        UpdateProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return new BaseResponse
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        _mapper.Map(request, user);

        var result = await _userManager.UpdateAsync(user);

        return new BaseResponse
        {
            IsSuccess = result.Succeeded,
            Message = result.Succeeded
                ? "Profile updated successfully"
                : "Failed to update profile"
        };
    }

    public async Task<BaseResponse> ChangePasswordAsync(
        string userId,
        ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return new BaseResponse
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        return new BaseResponse
        {
            IsSuccess = result.Succeeded,
            Message = result.Succeeded
                ? "Password changed successfully"
                : string.Join(", ", result.Errors.Select(x => x.Description))
        };
    }

    public async Task<BaseResponse> UpdateProfilePictureAsync(
        string userId,
        IFormFile file)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return new BaseResponse
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        var folderPath = Path.Combine(
            _env.WebRootPath,
            "profilephotos");

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
        {
            var oldPath = Path.Combine(
                _env.WebRootPath,
                user.ProfilePictureUrl.TrimStart('/'));

            if (File.Exists(oldPath))
                File.Delete(oldPath);
        }

        var extension =
            Path.GetExtension(file.FileName);

        var fileName =
            Guid.NewGuid().ToString() + extension;

        var fullPath =
            Path.Combine(folderPath, fileName);

        using var stream =
            new FileStream(fullPath, FileMode.Create);

        await file.CopyToAsync(stream);

        user.ProfilePictureUrl =
            "/profilephotos/" + fileName;

        var result = await _userManager.UpdateAsync(user);

        return new BaseResponse
        {
            IsSuccess = result.Succeeded,
            Message = result.Succeeded
                ? "Profile picture updated successfully"
                : "Failed to update profile picture"
        };
    }
}