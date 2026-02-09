using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class AuxiliaryHeating
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("remainingTime")]
    public int? RemainingTime { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }
}
