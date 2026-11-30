using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public CreatePropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Property Propriedade { get; set; }

    public SelectList Cidades { get; set; }

    public async Task OnGetAsync()
    {
        Cidades = new SelectList(await _context.Cities.ToListAsync(), "Id", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _context.Properties.AddAsync(Propriedade);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
