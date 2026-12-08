using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace AT_SistemaTuristico.Pages
{
    [AllowAnonymous] // oposto de [Authorize], permite acesso sem autenticação
    public class LoginModel : PageModel
    {
        // USUÁRIO E SENHA FIXOS PARA TESTE (EX 12)
        private const string UsuarioCorreto = "admin";
        private const string SenhaCorreta = "123";


        [BindProperty]
        public string Usuario { get; set; } = string.Empty;

        [BindProperty]
        public string Senha { get; set; } = string.Empty;

        [BindProperty]
        public string? ReturnUrl { get; set; }

        public string? MensagemErro { get; set; }

        ////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Usuario != UsuarioCorreto || Senha != SenhaCorreta)
            {
                MensagemErro = "Usuário ou senha inválidos.";
                return Page();
            }

            //-------------------------------------------------------------
            // Criação da identidade do usuário e do cookie de autenticação

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Usuario) // representa o nome do usuário
            };

            var cIdentidade = new ClaimsIdentity
            (
                claims, // representa a identidade autenticada
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var cPrincipal = new ClaimsPrincipal(cIdentidade); // representa o usuário autenticado pela aplicação

            await HttpContext.SignInAsync // realiza a autenticação de fato e cria o cookie
            (
                CookieAuthenticationDefaults.AuthenticationScheme,
                cPrincipal
            );

            //-------------------------------
            // Redirecionamento para a página

            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)) // verifica que não seja redirecionamento externo malicioso
            {
                return LocalRedirect(ReturnUrl);
            }
            return RedirectToPage("/Index");
        }
    }
}