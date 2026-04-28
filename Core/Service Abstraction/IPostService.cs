// ===============================
// 2. Interface => IPostService.cs
// ===============================

using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Community;

namespace JuniorFootball.Application.Interfaces.Services
{
    public interface IPostService
    {
        Task<BaseResponse> CreatePostAsync(string userId, CreatePostRequest request);

        Task<IEnumerable<PostResponse>> GetFeedAsync(string currentUserId);

        Task<BaseResponse> ToggleLikeAsync(string userId, string postId);

        Task<PostResponse?> GetPostByIdAsync(string postId);

        Task<BaseResponse> AddCommentAsync(string userId, string postId, string text);

        Task<BaseResponse> ToggleFollowAsync(string observerId, string targetId);

        Task<bool> UnlikePostAsync(string postId, string userId);

        Task<bool> DeleteCommentAsync(string commentId, string userId);

        Task<bool> DeletePostAsync(string postId, string userId);
    }
}