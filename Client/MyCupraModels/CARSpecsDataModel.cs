using Client.MyCupraModels;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARSpecsDataModel
{
    [JsonProperty("brand")]
    public VehicleBrandDataModel Brand { get; set; }

    [JsonProperty("colors")]
    public CARColorsResponseModel Colors { get; set; }

    [JsonProperty("heatedSeats")]
    public bool? HeatedSeats { get; set; }

    [JsonProperty("marketEntry")]
    public string MarketEntry { get; set; }

    [JsonProperty("modVersion")]
    public string ModVersion { get; set; }

    [JsonProperty("model")]
    public string Model { get; set; }

    [JsonProperty("modelYear")]
    public string ModelYear { get; set; }

    [JsonProperty("salesType")]
    public string SalesType { get; set; }

    [JsonProperty("steeringRight")]
    public bool? SteeringRight { get; set; }

    [JsonProperty("sunroof")]
    public bool? Sunroof { get; set; }

    [JsonProperty("vehicleModel")]
    public VehicleModelDataModel VehicleModel { get; set; }

    [JsonProperty("wheels")]
    public CARWheelsResponseModel Wheels { get; set; }
}
