using Core.Enums;

namespace Management.Dtos;

public class UpdateDto
{
    public Guid Id { get; set; }

    public UpdateType UpdateType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
