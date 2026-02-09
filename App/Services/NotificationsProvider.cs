using System.Collections.Concurrent;
using App.Dtos;
using Serilog.Events;

namespace App.Services;

public class NotificationsProvider : INotificationsProvider
{
    private ConcurrentQueue<NotificationDto> _notifications = new();
    private const int MaxNotifications = 100;

    public void StoreNotification(NotificationDto notification)
    {
        if (notification.Level < LogEventLevel.Warning)
        {
            return;
        }

        _notifications.Enqueue(notification);
        if (_notifications.Count > MaxNotifications)
        {
            _notifications.TryDequeue(out _);
        }
    }

    public (List<NotificationDto> Items, int TotalCount) GetNotifications(int skip = 0, int take = 50)
    {
        var notifications = _notifications.OrderByDescending(e => e.Timestamp).Skip(skip).Take(take).ToList();
        return (notifications, _notifications.Count);
    }
}
