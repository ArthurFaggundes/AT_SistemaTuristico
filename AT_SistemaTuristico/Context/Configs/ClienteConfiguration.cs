using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AT_SistemaTuristico.Models;

namespace AT_SistemaTuristico.Context.Configs
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Email).IsRequired().HasMaxLength(50);

            builder.HasMany(c => c.Reservas)
                .WithOne(r => r.Cliente)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Para fazer os testes do EX 07 >>
            builder.HasData (
                new Cliente { Id = 1, Nome = "João Silva", Email = "joao.silva@email.com" },
                new Cliente { Id = 2, Nome = "Carla Oliveira", Email = "carla.oliveira@email.com" },
                new Cliente { Id = 3, Nome = "Tião Veneno", Email = "tiao.veneno@email.com" });
        }
    }
}