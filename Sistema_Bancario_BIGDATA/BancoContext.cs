using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace BancoBigData.Models
{
    public class BancoContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<Tarjeta> Tarjetas { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
        public DbSet<Transferencia> Transferencias { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    ConfigurationManager.ConnectionStrings["LAPTOP-TDJDD876"].ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CuentaOrigen)
                .WithMany(c => c.TransferenciasOrigen)
                .HasForeignKey(t => t.IdCuentaOrigen)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CuentaDestino)
                .WithMany(c => c.TransferenciasDestino)
                .HasForeignKey(t => t.IdCuentaDestino)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Cedula).IsUnique();

            modelBuilder.Entity<Cuenta>()
                .HasIndex(c => c.NumeroCuenta).IsUnique();

            modelBuilder.Entity<Tarjeta>()
                .HasIndex(t => t.NumeroTarjeta).IsUnique();
        }
    }
}