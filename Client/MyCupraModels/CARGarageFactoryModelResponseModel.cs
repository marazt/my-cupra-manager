using Client.MyCupraModels;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARGarageFactoryModelResponseModel
{
    [JsonProperty("modYear")]
    public string? ModYear { get; set; }

    [JsonProperty("vehicleBrand")]
    public VehicleBrandDataModel? VehicleBrand { get; set; }

    [JsonProperty("vehicleModel")]
    public VehicleModelDataModel? VehicleModel { get; set; }
}
