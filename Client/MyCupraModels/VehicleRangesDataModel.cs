using Client.MyCupraModels;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleRangesDataModel
{
    [JsonProperty("ranges")]
    public List<VehicleRangeDataModel> Ranges { get; set; }
}
