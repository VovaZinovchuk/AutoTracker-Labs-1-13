
using Microsoft.EntityFrameworkCore;
using AutoTracker.Models;

namespace AutoTracker.Data;

public class AutoTrackerContext : DbContext
{
    public AutoTrackerContext(
        DbContextOptions<AutoTrackerContext> options)
        : base(options)
    {
    }

    public DbSet<CarLogEntry> CarLogEntries
        => Set<CarLogEntry>();

    public DbSet<CarCategory> CarCategories
        => Set<CarCategory>();

    public DbSet<Vehicle> Vehicles
        => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Конвертація decimal у double для SQLite
        b.Entity<CarLogEntry>()
            .Property(x => x.TotalCost)
            .HasConversion<double>();

        b.Entity<CarLogEntry>()
            .Property(x => x.FuelLiters)
            .HasConversion<double>();

        // Унікальний індекс із лабораторної №6
        b.Entity<CarLogEntry>()
            .HasIndex(x => new
            {
                x.Title,
                x.EntryDate,
                x.Odometer
            })
            .IsUnique();

        // Зв'язок запису з категорією
        b.Entity<CarLogEntry>()
            .HasOne(x => x.CarCategory)
            .WithMany()
            .HasForeignKey(x => x.CarCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Зв'язок запису з автомобілем
        b.Entity<CarLogEntry>()
            .HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
