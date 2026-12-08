using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Context;

namespace AT_SistemaTuristico.Pages.Ex11;

public class DetailsModel : PageModel
{
    private readonly ATContext _context;
    public DetailsModel(ATContext context)
    {
        _context = context;
    }

    public Destino Destino { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var destino = await _context.Destinos.FirstOrDefaultAsync(m => m.Id == id);
        if (destino is null)
        {
            return NotFound();
        }
        else
        {
            Destino = destino;
        }

        return Page();
    }
}
