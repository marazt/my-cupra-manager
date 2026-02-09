using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum VehicleModelDataModel
{
    [EnumMember(Value = "ATECA")]
    Ateca,

    [EnumMember(Value = "FORMENTOR")]
    Formentor,

    [EnumMember(Value = "BORN")]
    Born,

    [EnumMember(Value = "TAVASCAN")]
    Tavascan,

    [EnumMember(Value = "IBIZA")]
    Ibiza,

    [EnumMember(Value = "ARONA")]
    Arona,

    [EnumMember(Value = "TARRACO")]
    Tarraco,

    [EnumMember(Value = "TERRAMAR")]
    Terramar,

    [EnumMember(Value = "LEON")]
    Leon,

    [EnumMember(Value = "LEON_SP")]
    LeonSp,

    [EnumMember(Value = "UNKNOWN")]
    Unknown
}
