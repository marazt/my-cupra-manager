using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Engine
{
    [JsonProperty("fuelType")]
    public string FuelType { get; private set; }

    [JsonProperty("levelPct")]
    public double? Level { get; private set; }

    [JsonProperty("rangeKm")]
    public double? RangeKm { get; private set; }
}
