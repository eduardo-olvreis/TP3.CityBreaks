using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services;

public class PropertyService : IPropertyService
{
    private readonly CityBreaksContext _context;

    public PropertyService(CityBreaksContext context)
    {
        _context = context;
    }

    public async Task DeleteAsync(int id)
    {
        var propriedade = await _context.Properties.FindAsync(id);

        if (propriedade != null)
        {
            propriedade.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string cityName, string propertyName)
    {
        IQueryable<Property> consulta = _context.Properties
            .Include(p => p.City)
            .Where(p => p.DeletedAt == null);

        if (minPrice != null)
        {
            consulta = consulta.Where(p => p.PricePerNight >= minPrice);
        }

        if (maxPrice != null)
        {
            consulta = consulta.Where(p => p.PricePerNight <= maxPrice);
        }

        if (!string.IsNullOrEmpty(cityName))
        {
            consulta = consulta.Where(p => p.City.Name == cityName);
        }

        if (!string.IsNullOrEmpty(propertyName))
        {
            consulta = consulta.Where(p => p.Name.Contains(propertyName));
        }

        return await consulta.ToListAsync();
    }
}
