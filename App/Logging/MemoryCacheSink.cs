using App.Dtos;
using App.Services;
using Serilog.Events;
using Serilog.Formatting.Display;

namespace App.Logging;

public class MemoryCacheSink : IMemoryCacheSink
{
    private INotificationsProvider _notificationsProvider;

    private static readonly MessageTemplateTextFormatter _formatter = new("{Message:lj}", null);

    public MemoryCacheSink(INotificationsProvider notificationsProvider)
    {
        _notificationsProvider = notificationsProvider;
    }

    public void Emit(LogEvent logEvent)
    {
        if (!logEvent.Properties.TryGetValue("SourceContext", out var logEventContext))
        {
            logEventContext = new ScalarValue("Unknown");
        }
        _notificationsProvider.StoreNotification(new NotificationDto
        {
            Context = logEventContext.ToString().Replace("\"", string.Empty),
            Message = logEvent.RenderMessage(),
            Timestamp = DateTime.UtcNow,
            Level = logEvent.Level
        });
    }
}
