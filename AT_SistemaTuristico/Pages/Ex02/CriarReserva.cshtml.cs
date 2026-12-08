using AT_SistemaTuristico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Concurrent;

namespace AT_SistemaTuristico.Pages.Ex02
{
    public class CriarReservaModel : PageModel
    {
        private Action<string> loggerAction;
        private readonly ConcurrentQueue<string> _logs = new();
        string _caminhoArquivo = string.Empty;
        public string? savedFileName { get; private set; }

        ////////////////////////////////////////////////////////////////////////////

        [BindProperty]
        public int ClienteId { get; set; }
        [BindProperty]
        public int PacoteTuristicoId { get; set; }
        public string? Mensagem { get; set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public void OnPost()
        {
            if (ClienteId <= 0 || PacoteTuristicoId <= 0)
            {
                ModelState.AddModelError(string.Empty, "IDs informados estão inválidos");
                return;
            }

            Reserva reserva = new Reserva // Não cria a reserva no banco de dados, falta usar SaveChanges() do DbContext
            {
                ClienteId = ClienteId,
                PacoteTuristicoId = PacoteTuristicoId,
                DataReserva = DateTime.Now
            };

            ReservaLog();
            Registrar($"""
                Reserva criada: ClienteId: {reserva.ClienteId}, 
                PacoteTuristicoId: {reserva.PacoteTuristicoId}, 
                DataReserva: {DateTime.Now:dd/MM/yyyy HH:mm:ss}
                """);
            Mensagem = "Reserva criada com sucesso!";
        }

        ////////////////////////////////////////////////////////////////////////////
        //! O ideal é criar outra classe para esse log, mas como só pede em uma questão então fiz no mesmo

        public void ReservaLog()
        {
            string rotaPasta = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            if (!Directory.Exists(rotaPasta))
            {
                Directory.CreateDirectory(rotaPasta);
            }

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            savedFileName = $"reserva-{timestamp}.txt";

            _caminhoArquivo = Path.Combine(rotaPasta, savedFileName);

            loggerAction = LogToConsole;
            loggerAction += LogToFile;
            loggerAction += LogToMemory;
        }

        public void LogToConsole(string mensagem)
        {
            Console.WriteLine(mensagem);
        }

        public void LogToFile(string mensagem)
        {
            System.IO.File.AppendAllText(_caminhoArquivo, mensagem + Environment.NewLine);
        }

        public void LogToMemory(string mensagem)
        {
            _logs.Enqueue(mensagem);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public void Registrar(string mensagem)
        {
            loggerAction(mensagem);
        }

        public IEnumerable<string> ConsultarLogs()
        {
            return _logs.ToArray();
        }
    }
}
