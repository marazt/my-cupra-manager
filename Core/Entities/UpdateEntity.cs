using Core.Enums;

namespace Core.Entities;

public class UpdateEntity : BaseEntity
{
    public UpdateType UpdateType { get; set; }
}
