using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Services
{
    [JsonProperty("activeVentilation")]
    public ActiveVentilation ActiveVentilation { get; private set; }

    [JsonProperty("auxiliaryHeating")]
    public AuxiliaryHeating AuxiliaryHeating { get; private set; }

    [JsonProperty("charging")]
    public Charging Charging { get; private set; }

    [JsonProperty("climatisation")]
    public Climatisation Climatisation { get; private set; }

    [JsonProperty("windowHeating")]
    public WindowHeating WindowHeating { get; private set; }
}
