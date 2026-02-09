namespace Core.Entities;

public class TripGroupEntity : BaseEntity
{
    public HashSet<TripEntity> Trips { get; set; } = new();
}
