using AT_SistemaTuristico.Models;
using AT_SistemaTuristico.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AT_SistemaTuristico.Pages.Ex05
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly ISisTurService _atService;
        public CreatePacoteTuristicoModel(ISisTurService atService)
        { _atService = atService; }



        [BindProperty]
        [Required(ErrorMessage = "Informe o título do pacote turístico.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        /////////////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "A capacidade máxima é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Informe uma capacidade máxima válida.")]
        public int CapacidadeMaxima { get; set; } = 0;

        /////////////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "O preço do pacote turístico é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Informe um preço válido.")]
        public decimal Preco { get; set; } = 0;

        /////////////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        [Required(ErrorMessage = "A data de início é obrigatória.")]
        public DateTime DataInicio { get; set; } = DateTime.Today;

        public string? mensagem;

        /////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            if (DataInicio <= DateTime.Today)
            {
                ModelState.AddModelError("DataInicio", "A data de início não pode ser anterior ou igual à data atual.");
                return;
            }

            PacoteTuristico novoPacote = new PacoteTuristico
            {
                Titulo = Titulo,
                CapacidadeMaxima = CapacidadeMaxima,
                Preco = Preco,
                DataInicio = DataInicio
            };

            _atService.CriarPacoteTuristico(novoPacote);

            mensagem = $"Titulo: {novoPacote.Titulo}, " +
                        $"CapacidadeMaxima: {novoPacote.CapacidadeMaxima}, " +
                        $"Preco: {novoPacote.Preco}, " +
                        $"DataInicio: {novoPacote.DataInicio.ToShortDateString()}";
        }
    }
}
