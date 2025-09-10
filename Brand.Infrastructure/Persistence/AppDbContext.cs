using Brand.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brand.Infrastructure.Persistence
{
    // AppDbContext es la clase que representa la base de datos dentro de la aplicación.
    // Aquí definimos las tablas y configuraciones necesarias.
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // DbSet representa la tabla "MarcasAutos" en la base de datos.
        // Con esto podemos consultar, agregar, actualizar o borrar marcas de autos.
        public DbSet<MarcaAuto> MarcasAutos => Set<MarcaAuto>();

        // OnModelCreating se ejecuta al crear el modelo de base de datos.
        // Aquí configuramos reglas, restricciones y datos iniciales.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MarcaAuto>(e =>
            {
                // Nombre real de la tabla en la base de datos
                e.ToTable("MarcasAutos");

                // Definimos la clave primaria (Id)
                e.HasKey(x => x.Id);

                // Configuración de la columna Nombre:
                // - Obligatoria (IsRequired)
                // - Máximo 100 caracteres
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);

                // Creamos un índice único para que no se repitan nombres de marcas
                e.HasIndex(x => x.Nombre).IsUnique();

                // Datos iniciales (se insertan al crear la BD con migración)
                e.HasData(
                    new MarcaAuto { Id = 1, Nombre = "Toyota" },
                    new MarcaAuto { Id = 2, Nombre = "Honda" },
                    new MarcaAuto { Id = 3, Nombre = "Ford" }
                );
            });
        }
    }
}
