using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class TripsStatisticDailySummaryModel
{
    [JsonProperty("day")]
    public DayInfo Day { get; set; }

    [JsonProperty("values")]
    public List<DrivingMetric> Values { get; set; }

    public VehicleTripDataModel ToVehicleTripDataModel()
    {
        return new VehicleTripDataModel
        {
            AverageAuxConsumption = Values.Find(v => v.Id == "fuelConsumption")?.Value,
            AverageElectricConsumption = Values.Find(v => v.Id == "fuelConsumption")?.Value,
            AverageFuelConsumption = Values.Find(v => v.Id == "fuelConsumption")?.Value,
            AverageGasConsumption = Values.Find(v => v.Id == "fuelConsumption")?.Value,
            AverageRecuperation = Values.Find(v => v.Id == "fuelConsumption")?.Value,
            AverageSpeedKmph = Values.Find(v => v.Id == "speed")?.Value != null ? (int)Values.Find(v => v.Id == "speed").Value : 0,
            MileageKm = Values.Find(v => v.Id == "distanceDriven")?.Total != null ? (int)Values.Find(v => v.Id == "distanceDriven").Total : 0,
            // OverallMileageKm = Values.Find(v => v.Id == "NOT")?.Value != null ? (int)Values.Find(v => v.Id == "NOT").Value : 0,
            // StartMileageKm = Values.Find(v => v.Id == "NOT")?.Value != null ? (int)Values.Find(v => v.Id == "NOT").Value : 0,
            TravelTimeMinutes = Values.Find(v => v.Id == "drivingTime")?.Total != null ? (int)Values.Find(v => v.Id == "drivingTime").Total : 0,
            TripEndTimestamp = Day.Id.AddDays(1).AddSeconds(-1), // End of the day
            TripId = Day.Id.ToString("yyyyMMdd"),
            TripType = TripTypeDataModel.Short,
            VehicleType = VehicleTypeDataModel.Fuel // VehicleType is not provided in daily summary
        };
    }
}

public class DayInfo
{
    [JsonProperty("name")]
    public string Name { get; set; }

    // ISO 8601 string → DateTime
    [JsonProperty("id")]
    public DateTime Id { get; set; }

    [JsonProperty("displayDate")]
    public string DisplayDate { get; set; }
}

public class DrivingMetric
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("nameKey")]
    public string NameKey { get; set; }

    // Nullable because some metrics have null values
    [JsonProperty("value")]
    public double? Value { get; set; }

    [JsonProperty("unit")]
    public string Unit { get; set; }

    [JsonProperty("displayValue")]
    public string DisplayValue { get; set; }

    [JsonProperty("total")]
    public double? Total { get; set; }
}

