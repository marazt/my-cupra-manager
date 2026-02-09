using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class PreferredChargingTimeDataModel
{
    [JsonProperty("enabled")]
    public bool Enabled { get; private set; }

    [JsonProperty("endTimeLocal")]
    public string EndTimeLocal { get; private set; }

    [JsonProperty("id")]
    public int Id { get; private set; }

    [JsonProperty("startTimeLocal")]
    public string StartTimeLocal { get; private set; }
}
