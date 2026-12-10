using FinanzasPersonales.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasPersonales.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

       
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Gasto> Gastos { get; set; }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Categoria>(entidad =>
            {
                entidad.Property(c => c.Nombre).IsRequired().HasMaxLength(50);
                entidad.Property(c => c.Descripcion).HasMaxLength(200);
                entidad.HasIndex(c => c.Nombre).IsUnique(); // No puede haber dos categorías con el mismo nombre
            });

            
            modelBuilder.Entity<Gasto>(entidad =>
            {
                entidad.Property(g => g.Descripcion).IsRequired().HasMaxLength(100);
                entidad.Property(g => g.Monto).HasPrecision(18, 2); 

                
                entidad.HasOne(g => g.Categoria)
                       .WithMany(c => c.Gastos)
                       .HasForeignKey(g => g.CategoriaId)
                       .OnDelete(DeleteBehavior.Restrict); // No deja borrar una categoría que tenga gastos
            });

            // Datos iniciales 
            // Se insertan automáticamente al crear la base de datos
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Comida", Descripcion = "Supermercado, delivery, restaurantes" },
                new Categoria { Id = 2, Nombre = "Transporte", Descripcion = "Colectivo, nafta, Uber" },
                new Categoria { Id = 3, Nombre = "Servicios", Descripcion = "Luz, agua, gas, internet" },
                new Categoria { Id = 4, Nombre = "Entretenimiento", Descripcion = "Salidas, streaming, juegos" }
            );

            modelBuilder.Entity<Gasto>().HasData(
                new Gasto { Id = 1, Descripcion = "Compra en el supermercado", Monto = 25000m, Fecha = new DateTime(2026, 12, 1), CategoriaId = 1 },
                new Gasto { Id = 2, Descripcion = "Carga SUBE", Monto = 5000m, Fecha = new DateTime(2026, 12, 2), CategoriaId = 2 },
                new Gasto { Id = 3, Descripcion = "Factura de luz", Monto = 18500.50m, Fecha = new DateTime(2026, 12, 3), CategoriaId = 3 },
                new Gasto { Id = 4, Descripcion = "Suscripción a Netflix", Monto = 8999.99m, Fecha = new DateTime(2026, 12, 5), CategoriaId = 4 }
            );
        }
    }
}
