namespace Management.Dtos;

public class LocationDto
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
