namespace TruckTracker.Core.DTOs.Notifications;

public record NotificationDto(int Id, string Title, string Message, string? Link, bool IsRead, DateTime CreatedAt);
