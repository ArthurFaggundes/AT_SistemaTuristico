using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

namespace AT_SistemaTuristico.Pages.Ex08
{
    public class ViewNotesModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "O conteúdo do texto é obrigatório.")]
        public string conteudoArquivo { get; set; } = string.Empty;


        string _caminhoArquivo = string.Empty;
        public string? nomeArquivo { get; private set; }


        public List<string> arquivos { get; set; } = new();
        string rotaArquivos = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");

        /////////////////////////////////////////////////////////////////////////////

        public void OnGet()
        {
            if (Directory.Exists(rotaArquivos))
            {
                var files = Directory.GetFiles(rotaArquivos);

                arquivos = files.Select(arq => $"/files/{Path.GetFileName(arq)}").ToList();
            }
        }

        public IActionResult OnPost()
        {
            if (!Directory.Exists(rotaArquivos))
            {
                Directory.CreateDirectory(rotaArquivos);
            }

            nomeArquivo = $"nota-{DateTime.Now:yyyyMMddHHmmss}.txt";

            _caminhoArquivo = Path.Combine(rotaArquivos, nomeArquivo);
            System.IO.File.AppendAllText(_caminhoArquivo, conteudoArquivo + Environment.NewLine);

            return RedirectToPage(); // Para atualizar a página e já fazer o Get
        }
    }
}