using Client.MyCupraModels;
using Core.Enums;

namespace Management.Dtos;

public class ServiceActionDto
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public string? Description { get; set; }

    public DateTime? Date { get; set; }

    public ServiceActionType ActionType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public double? Price { get; set; }
}
