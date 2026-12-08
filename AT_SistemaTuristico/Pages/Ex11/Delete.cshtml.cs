using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Context;

namespace AT_SistemaTuristico.Pages.Ex11;

public class DeleteModel : PageModel
{
    private readonly ATContext _context;

    public DeleteModel(ATContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var destino = await _context.Destinos.FindAsync(id);
        if (destino != null)
        {
            destino.isDeleted = true;
            Console.WriteLine($"Destino {destino.Nome} marcado como excluído.");
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./IndexDestino");
    }
}
