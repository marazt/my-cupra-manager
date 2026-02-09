using System.ComponentModel.DataAnnotations;
using Core.Enums;

namespace Core.Entities;

public class ServiceActionEntity : BaseEntity
{
    public required Guid VehicleId { get; set; }

    public required VehicleEntity Vehicle { get; set; }

    [MaxLength(1024)]
    public string? Description { get; set; }

    public DateTime Date { get; set; }

    public ServiceActionType ActionType { get; set; }

    public double? Price { get; set; }
}
