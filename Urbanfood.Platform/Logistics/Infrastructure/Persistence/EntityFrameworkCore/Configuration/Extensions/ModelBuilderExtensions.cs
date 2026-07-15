using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;

namespace Urbanfood.Platform.Logistics.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyRiderConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Rider>().ToTable("riders");
        
        builder.Entity<Rider>().HasKey(r => r.Id);
        builder.Entity<Rider>().Property(r => r.Id)
            .IsRequired().ValueGeneratedOnAdd();
        
        builder.Entity<Rider>().Property(r => r.IsAvailable)
            .HasColumnName("is_available").IsRequired();
        
        builder.Entity<Rider>().Property(r => r.EDeliveryZone)
            .HasColumnName("delivery_zone").IsRequired().HasConversion<string>();

        builder.Entity<Rider>().Property(r => r.VehiclePlate)
            .HasConversion(
                plateObj => plateObj.Plate,             // Para guardar en BD (lo vuelve string)
                plateStr => new VehiclePlate(plateStr)  // Para leer de BD (lo vuelve Objeto)
            )
            .HasColumnName("vehicle_plate")
            .IsRequired();
            
        builder.Entity<Rider>().HasIndex(r => r.VehiclePlate).IsUnique();
     
    }
}