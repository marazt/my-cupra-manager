using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class Status
{
    [JsonProperty("category")]
    public string Category { get; set; }

    [JsonProperty("customerRelevance")]
    public bool? CustomerRelevance { get; set; }

    [JsonProperty("icon")]
    public string Icon { get; set; }

    [JsonProperty("iconColor")]
    public string IconColor { get; set; }

    [JsonProperty("notificationId")]
    public int? NotificationId { get; set; }

    [JsonProperty("priority")]
    public int? Priority { get; set; }

    [JsonProperty("priorityGroup")]
    public int? PriorityGroup { get; set; }

    [JsonProperty("serviceLead")]
    public bool? ServiceLead { get; set; }

    [JsonProperty("text")]
    public string Text { get; set; }
}
