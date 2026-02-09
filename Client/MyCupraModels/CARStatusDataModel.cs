using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARStatusDataModel
{
    [JsonProperty("doors")]
    public DoorsResponseModel Doors { get; set; }

    [JsonProperty("engine")]
    public string Engine { get; set; }

    [JsonProperty("hood")]
    public HoodResponseModel Hood { get; set; }

    [JsonProperty("lights")]
    public string Lights { get; set; }

    [JsonProperty("locked")]
    public bool? Locked { get; set; }

    [JsonProperty("sunRoof")]
    public string SunRoof { get; set; }

    [JsonProperty("trunk")]
    public TrunkResponseModel Trunk { get; set; }

    [JsonProperty("windows")]
    public WindowsResponseModel Windows { get; set; }
}
