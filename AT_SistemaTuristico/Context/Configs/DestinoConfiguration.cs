using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Context.Configs
{
    public class DestinoConfiguration : IEntityTypeConfiguration<Destino>
    {
        public void Configure(EntityTypeBuilder<Destino> builder)
        {
            builder.ToTable("Destinos");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Nome).IsRequired().HasMaxLength(100);
            builder.Property(d => d.isDeleted).IsRequired();

            builder.HasData(
                    new Destino { Id = 1, Nome = "Praia do Forte", isDeleted = false },
                    new Destino { Id = 2, Nome = "Cidade do Rio de Janeiro", isDeleted = false },
                    new Destino { Id = 3, Nome = "Serra do Cipó", isDeleted = false });
        }
    }
}
