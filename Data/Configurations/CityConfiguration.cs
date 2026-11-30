using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.Name).HasColumnName("Nome");

        builder.HasData(
            new City { Id = 1, Name = "Rio de Janeiro", CountryId = 1 },
            new City { Id = 2, Name = "São Paulo", CountryId = 1 },
            new City { Id = 3, Name = "Lisboa", CountryId = 2 },
            new City { Id = 4, Name = "Porto", CountryId = 2 },
            new City { Id = 5, Name = "Paris", CountryId = 3 }
        );
    }
}
