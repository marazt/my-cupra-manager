using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class RelationStatusDataModel
{
    [JsonProperty("status")]
    public string Status { get; set; }
}
