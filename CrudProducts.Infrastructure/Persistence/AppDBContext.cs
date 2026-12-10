using Microsoft.EntityFrameworkCore;
using CrudProducts.Core.Entities;

namespace CrudProducts.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Aquí agregaremos los DbSet (tablas) luego, por ejemplo:
        // public DbSet<Product> Products { get; set; }
        
        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Precio).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Cantidad).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Unidad).HasMaxLength(50);
                entity.Property(p => p.Proveedor).HasMaxLength(150);
                entity.Property(p => p.Descripcion).HasMaxLength(500);
                entity.Property(p => p.Imagen).HasMaxLength(500);
            });
        }
    }
}
