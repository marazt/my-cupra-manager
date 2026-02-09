using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class RecurringTimerDataModel
{
    [JsonProperty("recurringOn")]
    [NotNull]
    public RecurringOnDataModel RecurringOn { get; private set; }

    [JsonProperty("startTimeLocal")]
    public string StartTimeLocal { get; private set; }
}
