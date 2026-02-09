using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class ParkingPosition
{
    [JsonProperty("lat")]
    public double? Latitude { get; set; }

    [JsonProperty("lon")]
    public double? Longitude { get; set; }
}
