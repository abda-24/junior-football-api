namespace JuniorFootball.Application.DTOs.Auth;

public class AuthResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty; // Access Token
    public string RefreshToken { get; set; } = string.Empty; // السطر الجديد
    public DateTime RefreshTokenExpiration { get; set; } // السطر الجديد
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}