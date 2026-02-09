using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class DepartureTimesDataModel
{
    [JsonProperty("charging")]
    public bool Charging { get; private set; }

    [JsonProperty("climatisation")]
    public bool Climatisation { get; private set; }

    [JsonProperty("enabled")]
    public bool Enabled { get; private set; }

    [JsonProperty("id")]
    public int Id { get; private set; }

    [JsonProperty("preferredChargingTimes")]
    public List<PreferredChargingTimeDataModel> PreferredChargingTimes { get; private set; }

    [JsonProperty("recurringTimer")]
    public RecurringTimerDataModel RecurringTimer { get; private set; }

    [JsonProperty("singleTimer")]
    public SingleTimerDataModel SingleTimer { get; private set; }
}
