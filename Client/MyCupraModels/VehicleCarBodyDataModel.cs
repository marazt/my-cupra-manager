using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum VehicleCarBodyDataModel
{
    [EnumMember(Value = "DEFAULT")]
    Default,

    [EnumMember(Value = "ST")]
    St
}
