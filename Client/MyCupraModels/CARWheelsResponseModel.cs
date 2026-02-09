using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARWheelsResponseModel
{
    [JsonProperty("rims")]
    public string Rims { get; set; }

    [JsonProperty("tires")]
    public string Tires { get; set; }
}
