namespace JuniorFootball.Application.DTOs.Common;

public class BaseResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
}