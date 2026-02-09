using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Client.MyCupraModels;

public class CARConnectionDataModel
{
    [JsonProperty("connection")]
    [NotNull]
    public ConnectionStatus Connection { get; private set; }
}
