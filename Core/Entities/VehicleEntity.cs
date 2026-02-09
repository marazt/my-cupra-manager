using System.ComponentModel.DataAnnotations;

namespace Core.Entities;

public class VehicleEntity : BaseEntity
{
    [MaxLength(32)]
    public required string Vin { get; set; }

    [MaxLength(32)]
    public required string Nickname { get; set; }


    public HashSet<TripEntity> Trips { get; set; } = new();

    public HashSet<LocationEntity> Locations { get; set; } = new();
}
