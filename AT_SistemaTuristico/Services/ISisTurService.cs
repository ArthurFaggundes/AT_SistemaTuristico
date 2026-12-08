using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Services
{
    public interface ISisTurService
    {
        Task<List<Cliente>> GetAllClientes();

        Task<Cliente> GetClienteByName(string nome);

        Task<Cliente> GetClienteById(int id);

        Task<PacoteTuristico> GetPacoteById(int id);

        Task CriarReserva(Reserva reserva);

        Task CriarPacoteTuristico(PacoteTuristico pacote);
    }
}
