using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Context;

namespace AT_SistemaTuristico.Pages.Ex11;

public class EditModel : PageModel
{
    private readonly ATContext _context;

    public EditModel(ATContext context)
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
        Destino = destino;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Destino).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DestinoExists(Destino.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./IndexDestino");
    }

    private bool DestinoExists(int id)
    {
        return _context.Destinos.Any(e => e.Id == id);
    }
}
