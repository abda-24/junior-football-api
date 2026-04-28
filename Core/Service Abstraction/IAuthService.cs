using JuniorFootball.Application.DTOs.Auth;
using JuniorFootball.Application.DTOs.Common;
using Shared.DTOs.Google;
using System.Threading.Tasks;

namespace JuniorFootball.Application.Interfaces.Services;

public interface IAuthService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request);

    // الميثود اللي كانت ناقصة هنا
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);

    Task<BaseResponse> ForgetPasswordAsync(string email);
    Task<BaseResponse> VerifyOtpAsync(string email, string otp);
    Task<BaseResponse> ResetPasswordAsync(string email, string newPassword);
}