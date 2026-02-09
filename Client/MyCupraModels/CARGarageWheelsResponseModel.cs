using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARGarageWheelsResponseModel
{
    [JsonProperty("rims")]
    public string? Rims { get; set; }

    [JsonProperty("tires")]
    public string? Tires { get; set; }
}
