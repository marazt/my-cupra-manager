using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class WindowHeating
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }
}
