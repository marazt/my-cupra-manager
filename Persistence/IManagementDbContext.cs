using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Persistence;

public interface IManagementDbContext
{
    DbSet<VehicleEntity> Vehicles { get; set; }
    DbSet<TripEntity> Trips { get; set; }
    DbSet<TripGroupEntity> TripGroups { get; set; }
    DbSet<LocationEntity> Locations { get; set; }
    DbSet<UpdateEntity> Updates { get; set; }
    DbSet<ServiceActionEntity> ServiceActions { get; set; }
}
