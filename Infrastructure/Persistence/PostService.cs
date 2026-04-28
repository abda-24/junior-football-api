// ===============================
// 3. Service => PostService.cs
// ===============================

using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.DTOs.Community;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Domain.Enums;
using JuniorFootball.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace JuniorFootball.Application.Services
{
    public class PostService : IPostService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IWebHostEnvironment _env;

        public PostService(
            ApplicationDbContext context,
            INotificationService notificationService,
            IWebHostEnvironment env)
        {
            _context = context;
            _notificationService = notificationService;
            _env = env;
        }

        public async Task<BaseResponse> CreatePostAsync(string userId, CreatePostRequest request)
        {
            string? imagePath = null;

            if (request.File != null)
            {
                var extension = Path.GetExtension(request.File.FileName);

                var fileName = Guid.NewGuid().ToString() + extension;

                var folderPath = Path.Combine(_env.WebRootPath, "postsphotos");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);

                await request.File.CopyToAsync(stream);

                imagePath = "/postsphotos/" + fileName;
            }

            var post = new Post
            {
                UserId = userId,
                Content = request.Content,
                MediaUrl = imagePath,
                CreatedAt = DateTime.UtcNow
            };

            _context.Posts.Add(post);

            var result = await _context.SaveChangesAsync();

            return new BaseResponse
            {
                IsSuccess = result > 0,
                Message = result > 0
                    ? "Post created successfully"
                    : "Failed to create post"
            };
        }
        public async Task<IEnumerable<PostResponse>> GetFeedAsync(string currentUserId)
        {
            var followingIds = await _context.UserFollowers
                .Where(x => x.ObserverId == currentUserId)
                .Select(x => x.TargetId)
                .ToListAsync();

            followingIds.Add(currentUserId);

            return await _context.Posts
                .AsNoTracking()
                .Where(x => followingIds.Contains(x.UserId))
                .OrderByDescending(x => x.CreatedAt)
                .Select(p => new PostResponse
                {
                    Id = p.Id,
                    Content = p.Content,
                    MediaUrl = p.MediaUrl,
                    CreatedAt = p.CreatedAt,
                    UserId = p.UserId,
                    UserFullName = p.User.FullName,
                    UserProfilePicture = p.User.ProfilePictureUrl,
                    LikesCount = p.Likes.Count,
                    CommentsCount = p.Comments.Count,
                    IsLikedByCurrentUser = p.Likes.Any(l => l.UserId == currentUserId),

                    Comments = p.Comments.Select(c => new CommentResponse
                    {
                        Id = c.Id,
                        Text = c.Text,
                        CreatedAt = c.CreatedAt,
                        UserId = c.UserId,
                        UserFullName = c.User.FullName,
                        UserProfilePicture = c.User.ProfilePictureUrl
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<PostResponse?> GetPostByIdAsync(string postId)
        {
            var post = await _context.Posts
                .Include(x => x.User)
                .Include(x => x.Likes)
                .Include(x => x.Comments)
                .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == postId);

            if (post == null)
                return null;

            return new PostResponse
            {
                Id = post.Id,
                Content = post.Content,
                MediaUrl = post.MediaUrl,
                CreatedAt = post.CreatedAt,
                UserId = post.UserId,
                UserFullName = post.User.FullName,
                UserProfilePicture = post.User.ProfilePictureUrl,
                LikesCount = post.Likes.Count,
                CommentsCount = post.Comments.Count,

                Comments = post.Comments.Select(c => new CommentResponse
                {
                    Id = c.Id,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt,
                    UserId = c.UserId,
                    UserFullName = c.User.FullName,
                    UserProfilePicture = c.User.ProfilePictureUrl
                }).ToList()
            };
        }

        public async Task<BaseResponse> ToggleLikeAsync(string userId, string postId)
        {
            var like = await _context.PostLikes
                .FirstOrDefaultAsync(x => x.PostId == postId && x.UserId == userId);

            var post = await _context.Posts.FindAsync(postId);

            if (post == null)
            {
                return new BaseResponse
                {
                    IsSuccess = false,
                    Message = "Post not found"
                };
            }

            if (like != null)
            {
                _context.PostLikes.Remove(like);
            }
            else
            {
                _context.PostLikes.Add(new PostLike
                {
                    UserId = userId,
                    PostId = postId
                });
            }

            await _context.SaveChangesAsync();

            return new BaseResponse
            {
                IsSuccess = true,
                Message = "Done"
            };
        }

        public async Task<BaseResponse> AddCommentAsync(string userId, string postId, string text)
        {
            var comment = new Comment
            {
                UserId = userId,
                PostId = postId,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);

            await _context.SaveChangesAsync();

            return new BaseResponse
            {
                IsSuccess = true,
                Message = "Comment added"
            };
        }

        public async Task<BaseResponse> ToggleFollowAsync(string observerId, string targetId)
        {
            var follow = await _context.UserFollowers
                .FirstOrDefaultAsync(x =>
                    x.ObserverId == observerId &&
                    x.TargetId == targetId);

            if (follow != null)
            {
                _context.UserFollowers.Remove(follow);
            }
            else
            {
                _context.UserFollowers.Add(new UserFollower
                {
                    ObserverId = observerId,
                    TargetId = targetId
                });
            }

            await _context.SaveChangesAsync();

            return new BaseResponse
            {
                IsSuccess = true,
                Message = "Done"
            };
        }

        public async Task<bool> UnlikePostAsync(string postId, string userId)
        {
            var like = await _context.PostLikes
                .FirstOrDefaultAsync(x =>
                    x.PostId == postId &&
                    x.UserId == userId);

            if (like == null)
                return false;

            _context.PostLikes.Remove(like);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCommentAsync(string commentId, string userId)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(x => x.Id == commentId);

            if (comment == null)
                return false;

            if (comment.UserId != userId)
                throw new UnauthorizedAccessException();

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeletePostAsync(string postId, string userId)
        {
            var post = await _context.Posts
                .FirstOrDefaultAsync(x => x.Id == postId);

            if (post == null)
                return false;

            if (post.UserId != userId)
                throw new UnauthorizedAccessException();

            if (!string.IsNullOrEmpty(post.MediaUrl))
            {
                var oldPath = Path.Combine(
                    _env.WebRootPath,
                    post.MediaUrl.TrimStart('/'));

                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}