using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AT_SistemaTuristico.Pages.Ex01
{
    public class CalcularDescontoModel : PageModel
    {
        [BindProperty]
        public decimal precoOriginal { get; set; }
        public decimal? precoFinal { get; set; }
        public decimal? valorDesconto { get; set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////
        public delegate decimal CalculateDelegate(decimal preco);

        public decimal AplicarDescontoDezPorcento(decimal preco)
        {
            return preco * 0.90m; // equivalente a 90% do valor original
        }

        public decimal Calcular(decimal preco)
        {
            CalculateDelegate calc = AplicarDescontoDezPorcento;
            return calc(preco);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public void OnPost()
        {
            if (precoOriginal <= 0)
            {
                ModelState.AddModelError("precoOriginal", "O preço original deve ser maior que zero.");
                return;
            }
            precoFinal = Calcular(precoOriginal);
            valorDesconto = precoOriginal - precoFinal;
        }
    }
}
