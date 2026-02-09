namespace Core.Entities;

public class LocationEntity : BaseEntity
{
    public required VehicleEntity Vehicle { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}
