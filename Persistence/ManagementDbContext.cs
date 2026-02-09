using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class ManagementDbContext : DbContext, IManagementDbContext
{
    public ManagementDbContext(DbContextOptions<ManagementDbContext> options) : base(options)
    {
    }

    public DbSet<VehicleEntity> Vehicles { get; set; }
    public DbSet<TripEntity> Trips { get; set; }

    public DbSet<TripGroupEntity> TripGroups { get; set; }
    public DbSet<LocationEntity> Locations { get; set; }

    public DbSet<UpdateEntity> Updates { get; set; }

    public DbSet<ServiceActionEntity> ServiceActions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Vehicle
        modelBuilder.Entity<VehicleEntity>()
            .HasKey(x => x.Id);
        modelBuilder.Entity<VehicleEntity>()
            .HasIndex(x => x.Vin)
            .IsUnique();
        modelBuilder.Entity<VehicleEntity>()
            .Property(v => v.Id)
            .HasConversion(
                v => v.ToString(),
                v => Guid.Parse(v));

        // Trip
        modelBuilder.Entity<TripEntity>()
            .HasKey(x => x.Id);
        modelBuilder.Entity<TripEntity>()
            .HasIndex(x => x.TripId)
            .IsUnique();
        modelBuilder
            .Entity<TripEntity>()
            .Property(e => e.TripType)
            .HasConversion<string>();
        modelBuilder
            .Entity<TripEntity>()
            .Property(e => e.VehicleType)
            .HasConversion<string>();
        modelBuilder.Entity<TripEntity>()
            .Property(v => v.Id)
            .HasConversion(
                v => v.ToString(),
                v => Guid.Parse(v));

        // TripGroup
        modelBuilder.Entity<TripGroupEntity>()
            .HasKey(x => x.Id);
        modelBuilder.Entity<TripGroupEntity>()
            .Property(v => v.Id)
            .HasConversion(
                v => v.ToString(),
                v => Guid.Parse(v));

        // Location
        modelBuilder.Entity<LocationEntity>()
            .HasKey(x => x.Id);
        modelBuilder.Entity<LocationEntity>()
            .HasIndex(nameof(LocationEntity.Longitude), nameof(LocationEntity.Latitude), nameof(LocationEntity.CreatedAt))
            .IsUnique();
        modelBuilder.Entity<LocationEntity>()
            .Property(v => v.Id)
            .HasConversion(
                v => v.ToString(),
                v => Guid.Parse(v));

        // Update
        modelBuilder.Entity<UpdateEntity>()
            .HasKey(x => x.Id);
        modelBuilder
            .Entity<UpdateEntity>()
            .Property(e => e.UpdateType)
            .HasConversion<string>();
        modelBuilder.Entity<UpdateEntity>()
            .Property(v => v.Id)
            .HasConversion(
                v => v.ToString(),
                v => Guid.Parse(v));
    }
}
