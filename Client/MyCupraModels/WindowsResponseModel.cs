using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class WindowsResponseModel
{
    [JsonProperty("frontLeft")]
    public string FrontLeft { get; set; }

    [JsonProperty("frontRight")]
    public string FrontRight { get; set; }

    [JsonProperty("rearLeft")]
    public string RearLeft { get; set; }

    [JsonProperty("rearRight")]
    public string RearRight { get; set; }
}
