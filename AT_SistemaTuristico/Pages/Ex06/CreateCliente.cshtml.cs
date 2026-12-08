using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Pages.Ex06
{
    public class CreateClienteModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Informe o nome do cliente.")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres.")]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "O nome não pode conter números.")]
        public string nome { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe o email do cliente.")]
        [MinLength(3, ErrorMessage = "O email deve ter pelo menos 3 caracteres.")]
        [EmailAddress(ErrorMessage = "Informe um email válido.")]
        public string email { get; set; } = string.Empty;

        public string? mensagem;

        /////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            Cliente novoCliente = new Cliente
            {
                Nome = nome,
                Email = email
            };

            mensagem += $"Nome: {novoCliente.Nome}, Email: {novoCliente.Email}";
        }
    }
}
