using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class WarningsListDataModel
{
    [JsonProperty("statuses")]
    public List<Status> Statuses { get; set; }
}
