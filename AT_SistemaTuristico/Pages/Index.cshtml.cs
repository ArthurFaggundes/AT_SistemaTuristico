using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT_SistemaTuristico.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
            Console.WriteLine($"\n(Ex 12) Usuário autenticado: {User.Identity?.IsAuthenticated}\n");
        }
    }
}