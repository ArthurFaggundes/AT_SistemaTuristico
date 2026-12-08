using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT_SistemaTuristico.Pages.Ex03
{
    public class ValorReservaModel : PageModel
    {
        private Func<int, int, decimal>? calculaValorTotal;

        ////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        public int Dias { get; set; }

        [BindProperty]
        public int ValorDiaria { get; set; }

        public decimal? ValorTotal { get; set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public decimal Calcular(int dias, int valorDiaria)
        {
            calculaValorTotal = (dias, valorDiaria) => dias * valorDiaria;
            return calculaValorTotal(dias, valorDiaria);
        }

        ////////////////////////////////////////////////////////////////////////////
        public void OnPost()
        {

            if (Dias <= 0 || ValorDiaria <= 0)
            {
                ModelState.AddModelError(string.Empty, "Os valores devem ser maiores que zero.");
                return;
            }

            ValorTotal = Calcular(Dias, ValorDiaria);
        }

    }
}
