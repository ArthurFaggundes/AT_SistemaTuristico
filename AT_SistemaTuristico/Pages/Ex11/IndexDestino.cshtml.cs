using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Context;

namespace AT_SistemaTuristico.Pages.Ex11;

public class IndexDestinoModel : PageModel
{
    private readonly ATContext _context;

    public IndexDestinoModel(ATContext context)
    {
        _context = context;
    }

    public IList<Destino> Destino { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Destino = await _context.Destinos.ToListAsync();
    }
}
