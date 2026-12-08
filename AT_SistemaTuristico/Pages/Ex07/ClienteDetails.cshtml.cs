using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Services;

namespace AT_SistemaTuristico.Pages.Ex07
{
    public class ClienteDetailsModel : PageModel
    {
        //? exemplo:: /ClienteDetails/1 >> { Id = 1, Nome = "João Silva", Email = "joao.silva@email.com" }
        private readonly ISisTurService _atService;
        public ClienteDetailsModel(ISisTurService atService)
        { _atService = atService; }

        public Cliente Cliente { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var tempCliente = await _atService.GetClienteById(id);

            if (tempCliente == null) 
            {
                Console.WriteLine("Cliente não encontrado"); //! DEBUG
                return NotFound();
            }

            Cliente = tempCliente;

            return Page();
        }
    }
}
