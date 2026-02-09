using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class ActiveVentilation
{
    [JsonProperty("active")]
    public bool? Active { get; private set; }

    [JsonProperty("remainingTime")]
    public int? RemainingTime { get; private set; }

    [JsonProperty("status")]
    public string Status { get; private set; }
}
