using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Context;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Services
{
    public class SisTurService : ISisTurService
    {
        private readonly ATContext _context;
        public SisTurService(ATContext context)
            { _context = context; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public async Task<List<Cliente>> GetAllClientes()
        {
            return await _context.Clientes
                .AsNoTracking()
                .ToListAsync();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public async Task<Cliente> GetClienteByName(string name)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Nome == name);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public async Task<Cliente> GetClienteById(int id)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public async Task<PacoteTuristico> GetPacoteById(int id)
        {
            return await _context.PacotesTuristicos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public async Task CriarReserva(Reserva reserva)
        {
            reserva.CapacityReachedEvent += RegistrarCapacidadeAtingida;

            //int totalReservas = await _context.Reservas
            //    .CountAsync(r => r.PacoteTuristicoId == reserva.PacoteTuristicoId);

            //int capacidadeMaxima = await _context.PacotesTuristicos
            //    .Where(p => p.Id == reserva.PacoteTuristicoId)
            //    .Select(p => p.CapacidadeMaxima)
            //    .FirstAsync();

            //reserva.VerificarCapacidade(totalReservas, capacidadeMaxima);

            //if (totalReservas < capacidadeMaxima)
            //{
            //    _context.Reservas.Add(reserva);
            //    await _context.SaveChangesAsync();
            //}
        }

        private void RegistrarCapacidadeAtingida( int pacoteId, int totalReservas, int capacidadeMaxima)
        {
            Console.WriteLine( $"ALERTA: O pacote {pacoteId} ultrapassou sua capacidade!");
            Console.WriteLine($"Reservas: {totalReservas} | Capacidade: {capacidadeMaxima}");
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////
        
        public async Task CriarPacoteTuristico(PacoteTuristico pacote)
        {
            _context.PacotesTuristicos.Add(pacote);
            await _context.SaveChangesAsync();
        }
    }
}
