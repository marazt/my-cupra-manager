using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class TripsStatisticFilterModel
{
    [JsonProperty("nameKey")]
    public string NameKey { get; set; }

    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("field")]
    public string Field { get; set; }

    [JsonProperty("default")]
    public bool IsDefault { get; set; }
}
