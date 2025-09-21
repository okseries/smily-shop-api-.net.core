

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Aquí se agregan las entidades que se van a mapear a la base de datos
        // Ejemplo de entidades adicionales:
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoImagen> ProductoImagenes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ProductoTalla> ProductoTallas { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<DatosEnvio> DatosEnvios { get; set; }

        // Configuración adicional del modelo
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ejemplo de configuración personalizada:
        // Esto lo unico que hace es cambiar el nombre de la tabla en la base de datos
        modelBuilder.Entity<Role>().ToTable("Roles");

        // Configuración de precisión para propiedades decimal
        modelBuilder.Entity<Item>()
            .Property(i => i.Precio)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Orden>()
            .Property(o => o.Itebis)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Orden>()
            .Property(o => o.Subtotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Orden>()
            .Property(o => o.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Producto>()
            .Property(p => p.Precio)
            .HasPrecision(18, 2);

        // Configuración para propiedades decimal de Pago
        modelBuilder.Entity<Pago>()
            .Property(p => p.Monto)
            .HasPrecision(18, 2);

        // Configuración para el array de Tags como JSON
        modelBuilder.Entity<Producto>()
            .Property(p => p.Tags)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
            );

        // Configuración de relaciones uno a uno
        modelBuilder.Entity<Orden>()
            .HasOne(o => o.Pago)
            .WithOne(p => p.Orden)
            .HasForeignKey<Pago>(p => p.OrdenId);

        modelBuilder.Entity<Orden>()
            .HasOne(o => o.DatosEnvio)
            .WithOne(d => d.Orden)
            .HasForeignKey<DatosEnvio>(d => d.OrdenId);

        // Configuración para ProductoImagen
        modelBuilder.Entity<ProductoImagen>()
            .Property(pi => pi.Url)
            .HasMaxLength(500);

        modelBuilder.Entity<ProductoImagen>()
            .Property(pi => pi.AltText)
            .HasMaxLength(200);

        modelBuilder.Entity<ProductoImagen>()
            .HasIndex(pi => new { pi.ProductoId, pi.Orden })
            .IsUnique();
    }
    }

