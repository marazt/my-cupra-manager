using System.Runtime.Serialization;

namespace Client.MyCupraModels;

public enum TripTypeDataModel
{
    [EnumMember(Value = "SHORT")]
    Short,

    [EnumMember(Value = "LONG")]
    Long,

    [EnumMember(Value = "CYCLIC")]
    Cyclic
}
