using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Context;

namespace AT_SistemaTuristico.Pages.Ex11;

public class CreateModel : PageModel
{
    private readonly ATContext _context;

    public CreateModel(ATContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Destino Destino { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await TryUpdateModelAsync<Destino>(Destino)) // para proteger o contra ataques de overposting
        {
            _context.Destinos.Add(Destino);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage("./IndexDestino");
    }
}
