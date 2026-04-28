using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Domain.Enums;
using Shared.DTOs.Notifications;

namespace JuniorFootball.Application.Interfaces.Services;

public interface INotificationService
{
    Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId);
    Task<BaseResponse> MarkAsReadAsync(string notificationId, string userId);
    Task SendNotificationAsync(string userId, string message, NotificationType type, string? relatedEntityId = null);
}