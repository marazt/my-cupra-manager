using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class TrunkResponseModel
{
    [JsonProperty("locked")]
    public string Locked { get; set; }

    [JsonProperty("open")]
    public string Open { get; set; }
}
