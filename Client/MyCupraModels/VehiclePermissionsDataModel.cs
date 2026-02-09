using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class VehiclePermissionsDataModel
{
    [JsonProperty("batterySupportEnabled")]
    public bool BatterySupportEnabled { get; set; }
}
