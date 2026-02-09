using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class TripsStatisticModel
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("nameKey")]
    public string NameKey { get; set; }

    [JsonProperty("value")]
    public double Value { get; set; }

    [JsonProperty("unit")]
    public string Unit { get; set; }

    [JsonProperty("displayValue")]
    public string DisplayValue { get; set; }

    [JsonProperty("total")]
    public double? Total { get; set; }
}
