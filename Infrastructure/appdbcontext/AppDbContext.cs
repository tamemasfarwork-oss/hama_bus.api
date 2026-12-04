using System;
using System.Collections.Generic;
using Domin.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.appdbcontext;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Boarding> Boardings { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<BusLocation> BusLocations { get; set; }

    public virtual DbSet<Citizen> Citizens { get; set; }

    public virtual DbSet<CrowdingLevel> CrowdingLevels { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<RouteStop> RouteStops { get; set; }

    public virtual DbSet<Stop> Stops { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripCrowdingLog> TripCrowdingLogs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Boarding>(entity =>
        {
            entity.HasKey(e => e.BoardingId).HasName("PK__BOARDING__208F4161F75BF75A");

            entity.ToTable("BOARDINGS");

            entity.HasIndex(e => e.ClientId, "UQ_BOARDINGS_ClientId").IsUnique();

            entity.Property(e => e.BoardingId).HasColumnName("boarding_id");
            entity.Property(e => e.CitizenId).HasColumnName("citizen_id");
            entity.Property(e => e.ClientId).HasDefaultValueSql("(newid())", "DF_BOARDINGS_ClientId");
            entity.Property(e => e.DestinationStopId).HasColumnName("destination_stop_id");
            entity.Property(e => e.PassengerTypeAtBoarding)
                .HasMaxLength(30)
                .HasColumnName("passenger_type_at_boarding");
            entity.Property(e => e.ScanTime)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnName("scan_time");
            entity.Property(e => e.StopId).HasColumnName("stop_id");
            entity.Property(e => e.TripId).HasColumnName("trip_id");

            entity.HasOne(d => d.Citizen).WithMany(p => p.Boardings)
                .HasForeignKey(d => d.CitizenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOARDINGS_citizen");

            entity.HasOne(d => d.DestinationStop).WithMany(p => p.BoardingDestinationStops)
                .HasForeignKey(d => d.DestinationStopId)
                .HasConstraintName("FK_BOARDINGS_destination_stop");

            entity.HasOne(d => d.Stop).WithMany(p => p.BoardingStops)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOARDINGS_stop");

            entity.HasOne(d => d.Trip).WithMany(p => p.Boardings)
                .HasForeignKey(d => d.TripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOARDINGS_trip");
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.BusId).HasName("PK__BUS__6ACEF8ED227F600D");

            entity.ToTable("BUS");

            entity.HasIndex(e => e.PlateNumber, "UQ__BUS__87EF9F59A38B00F3").IsUnique();

            entity.Property(e => e.BusId).HasColumnName("bus_id");
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.PlateNumber)
                .HasMaxLength(30)
                .HasColumnName("plate_number");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Active")
                .HasColumnName("status");
        });

        modelBuilder.Entity<BusLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__BUS_LOCA__E7FEA497992A70B0");

            entity.ToTable("BUS_LOCATIONS");

            entity.HasIndex(e => new { e.BusId, e.RecordedAt }, "IX_BUS_LOCATIONS_bus_time").IsDescending(false, true);

            entity.HasIndex(e => new { e.TripId, e.RecordedAt }, "IX_BUS_LOCATIONS_trip_time").IsDescending(false, true);

            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");

            entity.HasOne(d => d.Bus).WithMany(p => p.BusLocations)
                .HasForeignKey(d => d.BusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BUS_LOCATIONS_BUS");

            entity.HasOne(d => d.Trip).WithMany(p => p.BusLocations)
                .HasForeignKey(d => d.TripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BUS_LOCATIONS_TRIPS");
        });

        modelBuilder.Entity<Citizen>(entity =>
        {
            entity.HasKey(e => e.CitizenId).HasName("PK__CITIZEN__F6CBBCF1DA8ED303");

            entity.ToTable("CITIZEN");

            entity.HasIndex(e => e.UserId, "UQ__CITIZEN__B9BE370EE67A237B").IsUnique();

            entity.HasIndex(e => e.NoId, "UQ__CITIZEN__E2D404C1AB79A45C").IsUnique();

            entity.Property(e => e.CitizenId).HasColumnName("citizen_id");
            entity.Property(e => e.DocumentUrl)
                .HasMaxLength(500)
                .HasColumnName("document_url");
            entity.Property(e => e.NoId)
                .HasMaxLength(50)
                .HasColumnName("no_id");
            entity.Property(e => e.PassengerType)
                .HasMaxLength(30)
                .HasColumnName("passenger_type");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VerificationStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasColumnName("verification_status");

            entity.HasOne(d => d.User).WithOne(p => p.Citizen)
                .HasForeignKey<Citizen>(d => d.UserId)
                .HasConstraintName("FK__CITIZEN__user_id__403A8C7D");
        });

        modelBuilder.Entity<CrowdingLevel>(entity =>
        {
            entity.HasKey(e => e.LevelId).HasName("PK__CROWDING__034616436A6D9074");

            entity.ToTable("CROWDING_LEVELS");

            entity.Property(e => e.LevelId)
                .ValueGeneratedNever()
                .HasColumnName("level_id");
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.DriverId).HasName("PK__DRIVERS__A411C5BDC7A19EA0");

            entity.ToTable("DRIVERS");

            entity.HasIndex(e => e.BadgeNumber, "UQ__DRIVERS__3E4D103EE3369296").IsUnique();

            entity.HasIndex(e => e.UserId, "UQ__DRIVERS__B9BE370E726306D9").IsUnique();

            entity.HasIndex(e => e.LicenseNumber, "UQ__DRIVERS__D482A0030B982019").IsUnique();

            entity.Property(e => e.DriverId).HasColumnName("driver_id");
            entity.Property(e => e.BadgeNumber)
                .HasMaxLength(50)
                .HasColumnName("badge_number");
            entity.Property(e => e.DriverType)
                .HasMaxLength(50)
                .HasColumnName("driver_type");
            entity.Property(e => e.LicenseExpiry).HasColumnName("license_expiry");
            entity.Property(e => e.LicenseNumber)
                .HasMaxLength(50)
                .HasColumnName("license_number");
            entity.Property(e => e.ShiftStatus)
                .HasMaxLength(30)
                .HasDefaultValue("OffDuty")
                .HasColumnName("shift_status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.Driver)
                .HasForeignKey<Driver>(d => d.UserId)
                .HasConstraintName("FK__DRIVERS__user_id__46E78A0C");
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.RouteId).HasName("PK__ROUTES__28F706FEA207BD5B");

            entity.ToTable("ROUTES");

            entity.HasIndex(e => e.RouteCode, "UQ__ROUTES__AC07D6338038D2E1").IsUnique();

            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.Direction)
                .HasMaxLength(50)
                .HasColumnName("direction");
            entity.Property(e => e.EndPoint)
                .HasMaxLength(150)
                .HasColumnName("end_point");
            entity.Property(e => e.EstimatedDuration).HasColumnName("estimated_duration");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.RouteCode)
                .HasMaxLength(30)
                .HasColumnName("route_code");
            entity.Property(e => e.RouteName)
                .HasMaxLength(150)
                .HasColumnName("route_name");
            entity.Property(e => e.StartPoint)
                .HasMaxLength(150)
                .HasColumnName("start_point");
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.HasKey(e => e.RouteStopsId).HasName("PK__ROUTE_ST__FCD4D92610F03063");

            entity.ToTable("ROUTE_STOPS");

            entity.HasIndex(e => new { e.RouteId, e.StopOrder }, "UQ_Route_StopOrder").IsUnique();

            entity.Property(e => e.RouteStopsId).HasColumnName("route_stops_id");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.StopId).HasColumnName("stop_id");
            entity.Property(e => e.StopOrder).HasColumnName("stop_order");

            entity.HasOne(d => d.Route).WithMany(p => p.RouteStops)
                .HasForeignKey(d => d.RouteId)
                .HasConstraintName("FK__ROUTE_STO__route__60A75C0F");

            entity.HasOne(d => d.Stop).WithMany(p => p.RouteStops)
                .HasForeignKey(d => d.StopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ROUTE_STO__stop___5FB337D6");
        });

        modelBuilder.Entity<Stop>(entity =>
        {
            entity.HasKey(e => e.StopId).HasName("PK__STOPS__86FBE18297AA16D3");

            entity.ToTable("STOPS");

            entity.Property(e => e.StopId).HasColumnName("stop_id");
            entity.Property(e => e.Aliases)
                .HasMaxLength(500)
                .HasColumnName("aliases");
            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(9, 6)")
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(9, 6)")
                .HasColumnName("longitude");
            entity.Property(e => e.StopName)
                .HasMaxLength(150)
                .HasColumnName("stop_name");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId).HasName("PK__TRIPS__302A5D9E14C1EB9F");

            entity.ToTable("TRIPS");

            entity.Property(e => e.TripId).HasColumnName("trip_id");
            entity.Property(e => e.BusId).HasColumnName("bus_id");
            entity.Property(e => e.Direction)
                .HasMaxLength(30)
                .HasColumnName("direction");
            entity.Property(e => e.DriverId).HasColumnName("driver_id");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.Shift)
                .HasMaxLength(30)
                .HasColumnName("shift");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Scheduled")
                .HasColumnName("status");
            entity.Property(e => e.TripDate).HasColumnName("trip_date");

            entity.HasOne(d => d.Bus).WithMany(p => p.Trips)
                .HasForeignKey(d => d.BusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TRIPS__bus_id__5535A963");

            entity.HasOne(d => d.Driver).WithMany(p => p.Trips)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TRIPS__driver_id__5441852A");

            entity.HasOne(d => d.Route).WithMany(p => p.Trips)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TRIPS__route_id__5629CD9C");
        });

        modelBuilder.Entity<TripCrowdingLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__TRIP_CRO__9E2397E0228AADF2");

            entity.ToTable("TRIP_CROWDING_LOGS");

            entity.HasIndex(e => new { e.TripId, e.RecordedAt }, "IX_CROWDING_LOGS_trip_time").IsDescending(false, true);

            entity.HasIndex(e => e.ClientId, "UQ_CROWDING_LOGS_ClientId").IsUnique();

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.ClientId).HasDefaultValueSql("(newid())", "DF_CROWDING_LOGS_ClientId");
            entity.Property(e => e.Crowding).HasColumnName("crowding");
            entity.Property(e => e.IsSynced).HasColumnName("is_synced");
            entity.Property(e => e.RecordedAt)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnName("recorded_at");
            entity.Property(e => e.Source)
                .HasMaxLength(30)
                .HasColumnName("source");
            entity.Property(e => e.StopId).HasColumnName("stop_id");
            entity.Property(e => e.SyncedAt).HasColumnName("synced_at");
            entity.Property(e => e.TripId).HasColumnName("trip_id");

            entity.HasOne(d => d.CrowdingNavigation).WithMany(p => p.TripCrowdingLogs)
                .HasForeignKey(d => d.Crowding)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CROWDING_LOGS_level");

            entity.HasOne(d => d.Stop).WithMany(p => p.TripCrowdingLogs)
                .HasForeignKey(d => d.StopId)
                .HasConstraintName("FK_CROWDING_LOGS_stop");

            entity.HasOne(d => d.Trip).WithMany(p => p.TripCrowdingLogs)
                .HasForeignKey(d => d.TripId)
                .HasConstraintName("FK__TRIP_CROW__trip___656C112C");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USERS__B9BE370F2060DBB7");

            entity.ToTable("USERS");

            entity.HasIndex(e => e.Gmail, "UQ__USERS__493D0C0ABFDB5A85").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "UQ__USERS__A1936A6B945C709F").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__USERS__F3DBC57277E8236B").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.Gmail)
                .HasMaxLength(150)
                .HasColumnName("gmail");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Citizen")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
