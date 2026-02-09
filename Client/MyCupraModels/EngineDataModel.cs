using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class EngineDataModel
{
    [JsonProperty("fuelType")]
    public string FuelType { get; private set; }

    [JsonProperty("rangeInKm")]
    public double RangeInKm { get; private set; }
}
