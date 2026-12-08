using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AT_SistemaTuristico.Pages.Ex04
{
    public class CadastrarReservaModel : PageModel
    {
        private readonly ISisTurService _atService;
        public CadastrarReservaModel(ISisTurService atService)
        { 
            _atService = atService;
        }

        ////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "A ID do cliente é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID do cliente válido.")]
        public int ClienteId { get; set; } = 0;

        [BindProperty]
        [Required(ErrorMessage = "O ID do pacote turístico é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um ID do pacote turístico válido.")]
        public int PacoteTuristicoId { get; set; } = 0;

        [BindProperty]
        [Required(ErrorMessage = "A data de início é obrigatória.")]
        public DateTime DataReserva { get; set; } = DateTime.Today;


        public int QuantReservas { get; set; }

        public string? Mensagem { get; set; }


        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public void OnPost()
        {
            if (ClienteId < 0 || PacoteTuristicoId < 0)
            {
                ModelState.AddModelError("ClienteId", "O ID do cliente está inválido.");
            }
            if (ClienteId < 0 || PacoteTuristicoId < 0)
            {
                ModelState.AddModelError("PacoteTuristicoId", "O ID do pacote turístico está inválido.");
            }
            if (DataReserva <= DateTime.Today)
            {
                ModelState.AddModelError("DataReserva", "A data da reserva deve ser uma data futura.");
            }
            if (ModelState.IsValid)
            {
                _atService.CriarReserva(new Reserva
                {
                    ClienteId = ClienteId,
                    PacoteTuristicoId = PacoteTuristicoId,
                    DataReserva = DataReserva
                });
                Mensagem = "Reserva criada com sucesso!";
            }
        }
    }
}
