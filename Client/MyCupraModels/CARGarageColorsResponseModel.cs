using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARGarageColorsResponseModel
{
    [JsonProperty("exterior")]
    public string? Exterior { get; set; }

    [JsonProperty("interior")]
    public string? Interior { get; set; }

    [JsonProperty("roof")]
    public string? Roof { get; set; }
}
