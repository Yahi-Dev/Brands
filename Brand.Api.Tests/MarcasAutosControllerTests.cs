using Brand.Domain.Dtos;
using System.Net.Http.Json;

namespace Brand.Api.Tests;

// Esta clase contiene pruebas para el controlador MarcasAutosController.
// Usa IClassFixture<TestWebAppFactory> para levantar la API real en un entorno de prueba.
public class MarcasAutosControllerTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    // El constructor recibe la fábrica de la API (TestWebAppFactory).
    // A través de ella creamos un HttpClient que puede hacer peticiones a la API en memoria.
    public MarcasAutosControllerTests(TestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Este test verifica que el endpoint GET /api/MarcasAutos funciona correctamente.
    [Fact]
    public async Task Get_DeberiaRetornar_AlMenosTresMarcas()
    {
        // 1. Hacemos una petición GET al endpoint de marcas
        var resp = await _client.GetAsync("/api/MarcasAutos");

        // 2. Verificamos que la respuesta fue exitosa (HTTP 200 OK)
        resp.EnsureSuccessStatusCode();

        // 3. Leemos la respuesta como lista de MarcaAutoDto
        var data = await resp.Content.ReadFromJsonAsync<List<MarcaAutoDto>>();

        // 4. Validamos que la lista no sea nula
        Assert.NotNull(data);

        // 5. Validamos que al menos haya 3 marcas en la respuesta
        Assert.True(data!.Count >= 3);

        // 6. Validamos que entre las marcas exista "Toyota"
        Assert.Contains(data, x => x.Nombre == "Toyota");
    }
}