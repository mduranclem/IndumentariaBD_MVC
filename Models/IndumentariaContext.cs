using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Para la configuración

namespace IndumentariaBD_MVC.Models
{
    public class IndumentariaContext : DbContext
    {
        // Constructor para la inyección de dependencias en ASP.NET Core MVC
        public IndumentariaContext(DbContextOptions<IndumentariaContext> options)
            : base(options)
        {
        }

        // --- DbSets (Colecciones de Tablas) ---
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        public DbSet<Sucursal> Sucursales { get; set; }
        public DbSet<Vendedor> Vendedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<ObjetivoMensual> ObjetivosMensuales { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // [EXISTENTE] Regla de unicidad para el email
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ----------------------------------------------------
            // SOLUCIÓN AL ERROR 1785 (Múltiples Rutas de Cascada)
            // ----------------------------------------------------

            // 1. Desactivamos ON DELETE CASCADE para Venta <-> Cliente
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Restrict); // Evita el borrado en cascada

            // 2. Desactivamos ON DELETE CASCADE para Venta <-> Sucursal
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Sucursal)
                .WithMany(s => s.Ventas)
                .HasForeignKey(v => v.IdSucursal)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Desactivamos ON DELETE CASCADE para Venta <-> Vendedor
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Vendedor)
                .WithMany(ve => ve.VentasRealizadas)
                .HasForeignKey(v => v.IdVendedor)
                .OnDelete(DeleteBehavior.Restrict);

            string adminHash = SeguridadHelper.HashearPassword("1234");
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    IdUsuario = 1, // Debemos especificar la Clave Primaria para la siembra
                    NombreUsuario = "admin",
                    ContrasenaHash = adminHash,
                    Rol = "Admin",
                    Activo = true,
                    Email = "admin@indumentaria.com" // Email de relleno
                }
                );

            base.OnModelCreating(modelBuilder);
        }
    }
}
