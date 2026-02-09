using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehicleRangeDataModel
{
    [JsonProperty("rangeName")]
    public RangeTypeDataModel RangeName { get; set; }
    // public string RangeName { get; set; }

    [JsonProperty("value")]
    public double Value { get; set; }
}
