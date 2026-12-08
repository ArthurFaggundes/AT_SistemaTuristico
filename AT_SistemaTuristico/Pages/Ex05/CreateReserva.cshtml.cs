using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Views;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Pages.Ex05
{
    public class CreateReservaModel : PageModel
    {
        [BindProperty]
        public CreateReservaViewModel reservaModel { get; set; } = new(); // para criar um campo de texto que originalmente não tem
        public string? mensagem;

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            if (reservaModel.DataReserva <= DateTime.Now)
            {
                ModelState.AddModelError("DataReserva", "A data da reserva não pode ser anterior ou igual à data atual.");
                return;
            }

            Reserva novaReserva = new Reserva
            {
                ClienteId = reservaModel.ClienteId,
                PacoteTuristicoId = reservaModel.PacoteTuristicoId,
                DataReserva = reservaModel.DataReserva
            };

            mensagem = $"ClienteId: {reservaModel.ClienteId}, " +
                        $"NomeCliente: {reservaModel.NomeCliente}, " +
                        $"PacoteTuristicoId: {reservaModel.PacoteTuristicoId}, " +
                        $"DataReserva: {reservaModel.DataReserva.ToShortDateString()}";
        }
    }
}
