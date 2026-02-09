using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class SingleTimerDataModel
{
    [JsonProperty("startDateTimeLocal")]
    public string StartDateTimeLocal { get; private set; }
}
