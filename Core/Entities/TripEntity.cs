using System.ComponentModel.DataAnnotations;
using Client.MyCupraModels;

namespace Core.Entities;

public class TripEntity : BaseEntity
{
    public required string TripId { get; set; }

    public required VehicleEntity Vehicle { get; set; }

    public TripGroupEntity? TripGroup { get; set; }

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

    [MaxLength(1024)]
    public string? Description { get; set; }

    public double? FuelAmount { get; set; }

    public double? FuelPrice { get; set; }

    public int NumberOfTravellers { get; set; }
}
