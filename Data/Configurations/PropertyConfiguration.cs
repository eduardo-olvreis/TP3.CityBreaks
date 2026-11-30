using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(100).HasColumnName("Nome");
        builder.Property(p => p.PricePerNight).HasColumnName("PrecoPorNoite");

        builder.HasData(
            new Property { Id = 1, Name = "Hotel Copacabana", PricePerNight = 450m, CityId = 1 },
            new Property { Id = 2, Name = "Pousada Santa Teresa", PricePerNight = 220m, CityId = 1 },
            new Property { Id = 3, Name = "Hotel Paulista", PricePerNight = 380m, CityId = 2 },
            new Property { Id = 4, Name = "Hostel Alfama", PricePerNight = 90m, CityId = 3 },
            new Property { Id = 5, Name = "Hotel Ribeira", PricePerNight = 150m, CityId = 4 },
            new Property { Id = 6, Name = "Hotel Montmartre", PricePerNight = 520m, CityId = 5 }
        );
    }
}
