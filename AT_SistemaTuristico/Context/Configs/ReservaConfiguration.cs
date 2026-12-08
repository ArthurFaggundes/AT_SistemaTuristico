using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Context.Configs
{
    public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {
            builder.ToTable("Reservas");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.DataReserva).HasColumnType("date").IsRequired();
            builder.Property(r => r.ClienteId).IsRequired();
            builder.Property(r => r.PacoteTuristicoId).IsRequired();

            builder.HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.PacoteTuristico)
                .WithMany()
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                    new Reserva { Id = 1, DataReserva = new DateTime(2027, 01, 15), ClienteId = 1, PacoteTuristicoId = 1 },
                    new Reserva { Id = 2, DataReserva = new DateTime(2027, 01, 16), ClienteId = 2, PacoteTuristicoId = 2 },
                    new Reserva { Id = 3, DataReserva = new DateTime(2027, 01, 17), ClienteId = 3, PacoteTuristicoId = 3 });
        }
    }
}
