using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Context.Configs
{
    public class PacoteTuristicoConfiguration : IEntityTypeConfiguration<PacoteTuristico>
    {
        public void Configure(EntityTypeBuilder<PacoteTuristico> builder)
        {
            builder.ToTable("Pacotes Turisticos");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Titulo).IsRequired().HasMaxLength(100);
            builder.Property(p => p.CapacidadeMaxima).IsRequired();
            builder.Property(p => p.Preco).HasPrecision(10, 2).IsRequired(); // necessario por ser decimal
            builder.Property(p => p.DataInicio).HasColumnType("date").IsRequired();

            builder.HasMany(p => p.Destinos)
                .WithMany()
                .UsingEntity(j => j.ToTable("PacoteDestino"));

            builder.HasData(
                 new PacoteTuristico { Id = 1, Titulo = "Praia do Forte só para você", CapacidadeMaxima = 1, Preco = 500.00m, DataInicio = new DateTime(2027, 01, 15) }, // Ex 04 para testar
                 new PacoteTuristico { Id = 2, Titulo = "Cidade do Rio de Janeiro para a Família", CapacidadeMaxima = 10, Preco = 750.00m, DataInicio = new DateTime(2027, 01, 16) },
                 new PacoteTuristico { Id = 3, Titulo = "Serra do Cipó para o Condomínio", CapacidadeMaxima = 50, Preco = 1000.00m, DataInicio = new DateTime(2027, 01, 17) });
        }
    }
}
