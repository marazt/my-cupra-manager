using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class DoorsResponseModel
{
    [JsonProperty("frontLeft")]
    public DoorResponseModel FrontLeft { get; set; }

    [JsonProperty("frontRight")]
    public DoorResponseModel FrontRight { get; set; }

    [JsonProperty("rearLeft")]
    public DoorResponseModel RearLeft { get; set; }

    [JsonProperty("rearRight")]
    public DoorResponseModel RearRight { get; set; }
}
