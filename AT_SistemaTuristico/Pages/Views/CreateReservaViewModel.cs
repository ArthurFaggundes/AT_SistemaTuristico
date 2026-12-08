using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Views
{
    public class CreateReservaViewModel
    {

        [BindProperty]
        [Required(ErrorMessage = "O ID do cliente é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID de um cliente válido.")]
        public int ClienteId { get; set; } = 0;

        /////////////////////////////////////////////////////////////////////////////////////

        [Required(ErrorMessage = "Informe o nome do cliente.")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
        public string NomeCliente { get; set; } = string.Empty;

        /////////////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "O ID do pacote turístico é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID de um pacote turístico válido.")]
        public int PacoteTuristicoId { get; set; } = 0;

        /////////////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "A data da reserva é obrigatória.")]
        public DateTime DataReserva { get; set; } = DateTime.Today;
    }
}
