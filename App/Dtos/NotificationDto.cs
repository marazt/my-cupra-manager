using Serilog.Events;

namespace App.Dtos;

public class NotificationDto
{
    public required string Context { get; set; }

    public required string Message { get; set; }
    public required DateTime Timestamp { get; set; }
    public required LogEventLevel Level { get; set; }
}
