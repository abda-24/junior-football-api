namespace JuniorFootball.Application.DTOs.Auth;

public class RefreshTokenRequest
{
    public string Token { get; set; } = string.Empty; // ده الـ Access Token المنتهي
    public string RefreshToken { get; set; } = string.Empty; // ده الـ Refresh Token
}