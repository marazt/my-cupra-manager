using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARGarageListDataModel
{
    [JsonProperty("vehicles")]
    public List<VehicleDataModel>? Vehicles { get; set; }
}
