using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARMileageDataModel
{
    [JsonProperty("mileageKm")]
    public int? MileageKm { get; private set; }
}
