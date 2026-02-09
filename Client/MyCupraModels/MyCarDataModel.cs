using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class MyCarDataModel
{
    [JsonProperty("engines")]
    public Engines Engines { get; private set; }

    [JsonProperty("services")]
    public Services Services { get; private set; }
}
