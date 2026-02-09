using Client.MyCupraModels;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleTripDataModelContainer
{
    // [JsonProperty("data")]
    // public List<VehicleTripDataModel> Trips { get; set; }

    [JsonProperty("data")]
    public VehicleTripDataModelData Data { get; set; }
}
