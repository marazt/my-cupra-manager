using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum VehicleTypeDataModel
{
    [EnumMember(Value = "ELECTRIC")]
    Electric,

    [EnumMember(Value = "HYBRID")]
    Hybrid,

    [EnumMember(Value = "GAS")]
    Gas,

    [EnumMember(Value = "FUEL")]
    Fuel
}
