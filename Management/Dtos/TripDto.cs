using Client.MyCupraModels;

namespace Management.Dtos;

public class TripDto
{
    public Guid Id { get; set; }

    public string TripId { get; set; }

    public Guid VehicleId { get; set; }

    public Guid? TripGroupId { get; set; }

    public double? AverageAuxConsumption { get; set; }

    public double? AverageElectricConsumption { get; set; }

    public double? AverageFuelConsumption { get; set; }

    public double? AverageGasConsumption { get; set; }

    public double? AverageRecuperation { get; set; }

    public int AverageSpeedKmph { get; set; }

    public int MileageKm { get; set; }

    public int OverallMileageKm { get; set; }

    public int StartMileageKm { get; set; }

    public int TravelTimeMinutes { get; set; }

    public DateTime TripEndTimestamp { get; set; }

    public DateTime ApproximateTripStartTimestamp { get; set; }

    public TripTypeDataModel TripType { get; set; }

    public VehicleTypeDataModel VehicleType { get; set; }

    public string? Description { get; set; }

    public double? FuelAmount { get; set; }

    public double? FuelPrice { get; set; }

    public List<LocationDto> Locations { get; set; } = new();

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int NumberOfTravellers { get; set; }
}
