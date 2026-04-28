using JuniorFootball.Application.DTOs.Common;
using JuniorFootball.Application.Interfaces.Services;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Domain.Enums;
using JuniorFootball.Infrastructure.Persistence.Context;
using JuniorFootball.Application.Hubs; // 👈 التعديل هنا
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Notifications;

namespace JuniorFootball.Application.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(ApplicationDbContext context, IHubContext<NotificationHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Message = n.Message,
                Type = n.Type.ToString(),
                RelatedEntityId = n.RelatedEntityId,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BaseResponse> MarkAsReadAsync(string notificationId, string userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification == null) return new BaseResponse { IsSuccess = false, Message = "Notification not found" };

        notification.IsRead = true;
        await _context.SaveChangesAsync();

        return new BaseResponse { IsSuccess = true, Message = "Marked as read" };
    }

    public async Task SendNotificationAsync(string userId, string message, NotificationType type, string? relatedEntityId = null)
    {
        var notification = new Notification
        {
            UserId = userId,
            Message = message,
            Type = type,
            RelatedEntityId = relatedEntityId
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        var notificationDto = new NotificationDto
        {
            Id = notification.Id,
            Message = notification.Message,
            Type = notification.Type.ToString(),
            RelatedEntityId = notification.RelatedEntityId,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };

        await _hubContext.Clients.Group(userId).SendAsync("ReceiveNotification", notificationDto);
    }
}