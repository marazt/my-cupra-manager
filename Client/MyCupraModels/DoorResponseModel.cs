using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class DoorResponseModel
{
    [JsonProperty("locked")]
    public string Locked { get; set; }

    [JsonProperty("open")]
    public string Open { get; set; }
}
