using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARGarageSpecsDataModel
{
    [JsonProperty("carBody")]
    public VehicleCarBodyDataModel? CarBody { get; set; }

    [JsonProperty("colors")]
    public CARGarageColorsResponseModel? Colors { get; set; }

    [JsonProperty("factoryModel")]
    public CARGarageFactoryModelResponseModel? FactoryModel { get; set; }

    [JsonProperty("heatedSeats")]
    public bool? HeatedSeats { get; set; }

    [JsonProperty("marketEntry")]
    public string? MarketEntry { get; set; }

    [JsonProperty("modVersion")]
    public string? ModVersion { get; set; }

    [JsonProperty("salesType")]
    public string? SalesType { get; set; }

    [JsonProperty("steeringRight")]
    public bool? SteeringRight { get; set; }

    [JsonProperty("sunroof")]
    public bool? Sunroof { get; set; }

    [JsonProperty("wheels")]
    public CARGarageWheelsResponseModel? Wheels { get; set; }
}
