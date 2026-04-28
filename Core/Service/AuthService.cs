using Google.Apis.Auth;
using JuniorFootball.Application.DTOs.Auth;
using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Google;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtProvider _jwtProvider;
    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IJwtProvider jwtProvider,
        IEmailService emailService)
    {
        _userManager = userManager;
        _jwtProvider = jwtProvider;
        _emailService = emailService;
    }

    // ميثود خاصة لتوليد الـ Refresh Token بشكل مشفر وآمن
    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var userExists = await _userManager.FindByEmailAsync(request.Email);
        if (userExists != null)
        {
            return new RegisterResponse { IsSuccess = false, Message = "User already exists" };
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            Country = request.Country,
            DateOfBirth = request.DateOfBirth,
            PlayingPosition = (PlayingPosition)request.PlayingPosition
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return new RegisterResponse { IsSuccess = false, Message = string.Join(", ", result.Errors.Select(e => e.Description)) };
        }

        return new RegisterResponse
        {
            IsSuccess = true,
            Message = "User registered successfully. Please login."
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user == null)
        {
            return new AuthResponse { IsSuccess = false, Message = "Invalid credentials" };
        }

        var passwordHasher = new PasswordHasher<ApplicationUser>();
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return new AuthResponse { IsSuccess = false, Message = "Invalid credentials" };
        }

        var token = _jwtProvider.GenerateToken(user);
        var refreshToken = GenerateRefreshToken();

        // حفظ الـ Refresh Token في الداتابيز
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30); // صالح لمدة 30 يوم
        await _userManager.UpdateAsync(user);

        return new AuthResponse
        {
            IsSuccess = true,
            Token = token,
            RefreshToken = refreshToken,
            RefreshTokenExpiration = user.RefreshTokenExpiryTime,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Message = "Login successful"
        };
    }

    public async Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken);
            var user = await _userManager.FindByEmailAsync(payload.Email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = payload.Email.Split('@')[0],
                    Email = payload.Email,
                    FullName = payload.Name,
                    ProfilePictureUrl = payload.Picture,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    return new AuthResponse { IsSuccess = false, Message = "Failed to create user from Google account." };
                }
            }

            var token = _jwtProvider.GenerateToken(user);
            var refreshToken = GenerateRefreshToken();

            // حفظ الـ Refresh Token في الداتابيز
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);
            await _userManager.UpdateAsync(user);

            return new AuthResponse
            {
                IsSuccess = true,
                Token = token,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = user.RefreshTokenExpiryTime,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Message = "Login successful"
            };
        }
        catch (InvalidJwtException)
        {
            return new AuthResponse { IsSuccess = false, Message = "Invalid Google Token." };
        }
    }

    // الميثود الجديدة لتجديد التوكن
    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        // البحث عن المستخدم باستخدام الـ Refresh Token
        var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return new AuthResponse { IsSuccess = false, Message = "Invalid or expired refresh token. Please login again." };
        }

        // لو التوكن سليم، بنعمل واحد جديد
        var newAccessToken = _jwtProvider.GenerateToken(user);
        var newRefreshToken = GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        await _userManager.UpdateAsync(user);

        return new AuthResponse
        {
            IsSuccess = true,
            Token = newAccessToken,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiration = user.RefreshTokenExpiryTime,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Message = "Token refreshed successfully"
        };
    }

    public async Task<BaseResponse> ForgetPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return new BaseResponse { IsSuccess = false, Message = "User not found" };
        }

        var otp = new Random().Next(100000, 999999).ToString();

        await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "PasswordResetOTP");
        await _userManager.SetAuthenticationTokenAsync(user, "Default", "PasswordResetOTP", otp);

        await _emailService.SendEmailAsync(user.Email!, "Reset Your Password", $"Your OTP code is: {otp}");

        return new BaseResponse { IsSuccess = true, Message = "OTP sent to your email" };
    }

    public async Task<BaseResponse> VerifyOtpAsync(string email, string otp)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return new BaseResponse { IsSuccess = false, Message = "User not found" };
        }

        var savedOtp = await _userManager.GetAuthenticationTokenAsync(user, "Default", "PasswordResetOTP");

        if (savedOtp != otp)
        {
            return new BaseResponse { IsSuccess = false, Message = "Invalid OTP" };
        }

        await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "PasswordResetOTP");

        return new BaseResponse { IsSuccess = true, Message = "OTP Verified" };
    }

    public async Task<BaseResponse> ResetPasswordAsync(string email, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return new BaseResponse { IsSuccess = false, Message = "User not found" };
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            return new BaseResponse { IsSuccess = false, Message = string.Join(", ", result.Errors.Select(e => e.Description)) };
        }

        return new BaseResponse { IsSuccess = true, Message = "Password reset successfully" };
    }
}