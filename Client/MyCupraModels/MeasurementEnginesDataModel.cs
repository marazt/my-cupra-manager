using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class MeasurementEnginesDataModel
{
    [JsonProperty("primary")]
    public EngineDataModel Primary { get; private set; }

    [JsonProperty("secondary")]
    public EngineDataModel Secondary { get; private set; }
}
