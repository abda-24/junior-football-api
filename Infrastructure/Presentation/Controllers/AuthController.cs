using JuniorFootball.Application.DTOs.Auth;
using JuniorFootball.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Auth;
using Shared.DTOs.Google;
using System.Threading.Tasks;

namespace JuniorFootball.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);
        if (!response.IsSuccess) return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        if (!response.IsSuccess) return Unauthorized(response);
        return Ok(response);
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
    {
        if (string.IsNullOrEmpty(request.IdToken))
            return BadRequest(new { Message = "IdToken is required." });

        var response = await _authService.GoogleLoginAsync(request);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }

    // الـ Endpoint الجديدة لتجديد التوكن
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var response = await _authService.RefreshTokenAsync(request);
        if (!response.IsSuccess) return Unauthorized(response); // بنرجع Unauthorized عشان لو التوكن منتهي يروح لصفحة اللوجين
        return Ok(response);
    }

    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
    {
        var response = await _authService.ForgetPasswordAsync(request.Email);
        if (!response.IsSuccess) return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var response = await _authService.VerifyOtpAsync(request.Email, request.Otp);
        if (!response.IsSuccess) return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var response = await _authService.ResetPasswordAsync(request.Email, request.NewPassword);
        if (!response.IsSuccess) return BadRequest(response);
        return Ok(response);
    }
}