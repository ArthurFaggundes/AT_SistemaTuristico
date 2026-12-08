namespace AT_SistemaTuristico.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int PacoteTuristicoId { get; set; }
        public DateTime DataReserva { get; set; }
        public virtual Cliente Cliente { get; set; } = null!;
        public virtual PacoteTuristico PacoteTuristico { get; set; } = null!;

        ////////////////////////////////////////////////////////////////////////////

        // Ex 04 
        public event CapMaxed? CapacityReachedEvent;
        public delegate void CapMaxed(int pacoteId, int totalReservas, int capMaxima);

        public void VerificarCapacidade(int totalReservas, int capMaxima)
        {
            if (totalReservas == capMaxima + 1) // Para rodar só uma vez para teste
            {
                CapacityReachedEvent?.Invoke(PacoteTuristicoId, totalReservas, capMaxima);

                Console.WriteLine($"ALERTA: O pacote {PacoteTuristicoId} ultrapassou sua capacidade!");
                Console.WriteLine($"Reservas: {totalReservas} | Capacidade: {capMaxima}");
            }
        }
    }
}
