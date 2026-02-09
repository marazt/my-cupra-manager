using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class RecurringOnDataModel
{
    [JsonProperty("fridays")]
    public bool? Fridays { get; private set; }

    [JsonProperty("mondays")]
    public bool? Mondays { get; private set; }

    [JsonProperty("saturdays")]
    public bool? Saturdays { get; private set; }

    [JsonProperty("sundays")]
    public bool? Sundays { get; private set; }

    [JsonProperty("thursdays")]
    public bool? Thursdays { get; private set; }

    [JsonProperty("tuesdays")]
    public bool? Tuesdays { get; private set; }

    [JsonProperty("wednesdays")]
    public bool? Wednesdays { get; private set; }
}
