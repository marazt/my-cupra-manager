using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleTripDataModel
{
    [JsonProperty("averageAuxConsumption")]
    public double? AverageAuxConsumption { get; set; }

    [JsonProperty("averageElectricConsumption")]
    public double? AverageElectricConsumption { get; set; }

    [JsonProperty("averageFuelConsumption")]
    public double? AverageFuelConsumption { get; set; }

    [JsonProperty("averageGasConsumption")]
    public double? AverageGasConsumption { get; set; }

    [JsonProperty("averageRecuperation")]
    public double? AverageRecuperation { get; set; }

    [JsonProperty("averageSpeedKmph")]
    public int AverageSpeedKmph { get; set; }

    [JsonProperty("mileageKm")]
    public int MileageKm { get; set; }

    [JsonProperty("overallMileageKm")]
    public int OverallMileageKm { get; set; }

    [JsonProperty("startMileageKm")]
    public int StartMileageKm { get; set; }

    [JsonProperty("travelTime")]
    public int TravelTimeMinutes { get; set; }

    [JsonProperty("tripEndTimestamp")]
    public DateTime TripEndTimestamp { get; set; }

    [JsonProperty("tripId")]
    public string TripId { get; set; }

    [JsonProperty("tripType")]
    public TripTypeDataModel TripType { get; set; }

    [JsonProperty("vehicleType")]
    public VehicleTypeDataModel VehicleType { get; set; }
}
