using Brand.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Brand.Api.Tests;

// Se usa en pruebas de integración para arrancar la API completa en un entorno controlado.
public class TestWebAppFactory : WebApplicationFactory<Program>
{
    // Aquí personalizamos cómo se va a configurar la aplicación en los tests.
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1. Quitamos la configuración original de DbContext (que usa Postgres) para reemplazarla y usar InMemory.
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null) services.Remove(descriptor);

            // 2. Registramos un DbContext usando una base de datos en memoria.
            // Esto evita usar Postgres real y permite que los tests sean rápidos y aislados.
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseInMemoryDatabase("BrandsTestDb"));

            // 3. Creamos un scope para inicializar y sembrar la base de datos de prueba.
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            // 4. Sembramos datos iniciales manualmente.
            // Nota: InMemory no ejecuta HasData de las migraciones automáticamente.
            if (!db.MarcasAutos.Any())
            {
                db.MarcasAutos.AddRange(
                    new() { Id = 1, Nombre = "Toyota" },
                    new() { Id = 2, Nombre = "Honda" },
                    new() { Id = 3, Nombre = "Ford" }
                );
                db.SaveChanges();
            }
        });
    }
}