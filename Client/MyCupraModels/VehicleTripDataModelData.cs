using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleTripDataModelData
{
    [JsonProperty("displayDate")]
    public string DateRange { get; set; }

    [JsonProperty("tripsStatistics")]
    public List<TripsStatisticModel> TripsStatistics { get; set; }

    [JsonProperty("filters")]
    public List<TripsStatisticFilterModel> Filters { get; set; }

    [JsonProperty("dailySummary")]
    protected List<TripsStatisticDailySummaryModel> DailySummary { get; set; }

    public List<VehicleTripDataModel> VehicleTripDataModels()
    {
        var tripDataModels = new List<VehicleTripDataModel>();
        foreach (var dailySummary in DailySummary)
        {
            var trip = dailySummary.ToVehicleTripDataModel();
            if (trip.MileageKm > 0)
            {
                tripDataModels.Add(trip);
            }
        }
        return tripDataModels;
    }
}

