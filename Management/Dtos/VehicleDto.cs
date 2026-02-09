namespace Management.Dtos;

public class VehicleDto
{
    public Guid Id { get; set; }

    public string Vin { get; set; }

    public string Nickname { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
