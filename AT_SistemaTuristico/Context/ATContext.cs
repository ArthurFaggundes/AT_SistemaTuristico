using Microsoft.EntityFrameworkCore;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Context
{
    public class ATContext : DbContext
    {
        public ATContext() { }
        public ATContext(DbContextOptions<ATContext> options) : base(options) { }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<Destino> Destinos { get; set; }
        public virtual DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public virtual DbSet<Reserva> Reservas { get; set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ATContext).Assembly);
        }
    }
}
