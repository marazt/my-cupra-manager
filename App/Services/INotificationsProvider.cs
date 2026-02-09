using App.Dtos;

namespace App.Services;

public interface INotificationsProvider
{
    public void StoreNotification(NotificationDto notification);
    public (List<NotificationDto> Items, int TotalCount) GetNotifications(int skip = 0, int take = 50);
}
