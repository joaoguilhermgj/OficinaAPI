using Microsoft.EntityFrameworkCore;
using Oficina.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Oficina.Infrastructure.Identity;

namespace Oficina.Infrastructure.Context
{
    public class OficinaDbContext : IdentityDbContext<ApplicationUser>
    {

        public OficinaDbContext(DbContextOptions<OficinaDbContext> options) : base(options)
        {

        }

        public DbSet<Veiculo> Veiculos => Set<Veiculo>();
        public DbSet<Cliente> Clientes => Set<Cliente>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Cliente>(entity =>                                    
            {
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Cpf).IsRequired().HasMaxLength(11);
                entity.Property(c => c.Telefone).HasMaxLength(15);
                entity.Property(c => c.Email).HasMaxLength(100);

                entity.HasIndex(c => c.Cpf).IsUnique();
            });


            builder.Entity<Veiculo>(entity =>
            {
                entity.Property(v => v.Placa).IsRequired().HasMaxLength(7);
                entity.Property(v => v.Marca).IsRequired().HasMaxLength(50);
                entity.Property(v => v.Modelo).IsRequired().HasMaxLength(50);
                entity.Property(v => v.Cor).HasMaxLength(30);
                entity.Property(v => v.Tipo).HasConversion<string>().HasMaxLength(20);
                entity.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);

                entity.HasIndex(v => v.Placa).IsUnique();

                entity.HasOne(v => v.Cliente)                                   
                .WithMany(c => c.Veiculos)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            
        }
    }
}
