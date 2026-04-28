using System.Security.Claims;
using JuniorFootball.Application.DTOs.Community;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JuniorFootball.Api.Controllers;

public record CommentRequestDto(string Text);

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    private string GetUserId()
        => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromForm] CreatePostRequest request)
    {
        var response = await _postService.CreatePostAsync(GetUserId(), request);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed()
    {
        var feed = await _postService.GetFeedAsync(GetUserId());
        return Ok(feed);
    }

    [HttpGet("{postId}")]
    public async Task<IActionResult> GetPostById(string postId)
    {
        var post = await _postService.GetPostByIdAsync(postId);

        if (post == null)
            return NotFound();

        return Ok(post);
    }

    [HttpPost("{postId}/like")]
    public async Task<IActionResult> ToggleLike(string postId)
    {
        var result = await _postService.ToggleLikeAsync(GetUserId(), postId);
        return Ok(result);
    }
    
    [HttpPost("{postId}/comment")]
    public async Task<IActionResult> AddComment(
        string postId,
        [FromBody] CommentRequestDto request)
    {
        var result = await _postService.AddCommentAsync(
            GetUserId(),
            postId,
            request.Text);

        return Ok(result);
    }

    [HttpDelete("{postId}")]
    public async Task<IActionResult> DeletePost(string postId)
    {
        var result = await _postService.DeletePostAsync(postId, GetUserId());

        if (!result)
            return BadRequest();

        return Ok();
    }
}