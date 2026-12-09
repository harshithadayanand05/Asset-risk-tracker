using AssetRiskTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetRiskTracker.Api.Data;

/// <summary>
/// Entity Framework Core database context for Asset Risk Tracker.
/// Configures tables, relationships, delete behaviors, and enum string conversions.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<Issue> Issues => Set<Issue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration: enforce unique emails and store Role as a readable string.
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Role)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });

        // Asset configuration: store Type and RiskLevel enums as readable strings.
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.Property(a => a.Type)
                  .HasConversion<string>()
                  .HasMaxLength(30);

            entity.Property(a => a.RiskLevel)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });

        // Inspection configuration:
        // - Deleting an Asset cascades to its Inspections.
        // - Deleting a User is restricted so historical audit trails are never silently lost.
        modelBuilder.Entity<Inspection>(entity =>
        {
            entity.HasOne(i => i.Asset)
                  .WithMany(a => a.Inspections)
                  .HasForeignKey(i => i.AssetId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Inspector)
                  .WithMany(u => u.Inspections)
                  .HasForeignKey(i => i.InspectorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Issue configuration: store Severity and Status enums as readable strings.
        modelBuilder.Entity<Issue>(entity =>
        {
            entity.Property(issue => issue.Severity)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.Property(issue => issue.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(issue => issue.Inspection)
                  .WithMany(i => i.Issues)
                  .HasForeignKey(issue => issue.InspectionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
