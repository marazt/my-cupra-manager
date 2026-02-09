using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Engines
{
    [JsonProperty("primary")]
    public Engine Primary { get; private set; }

    [JsonProperty("secondary")]
    public Engine Secondary { get; private set; }
}
