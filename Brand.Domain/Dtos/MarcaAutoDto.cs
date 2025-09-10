namespace Brand.Domain.Dtos
{
    // MarcaAutoDto es un "Data Transfer Object".
    // Es decir, un modelo ligero que usamos para enviar datos hacia afuera,
    // por ejemplo en las respuestas de la API.
    //
    // En este caso, representa una marca de auto con:
    // - Id: identificador único de la marca
    // - Nombre: el nombre de la marca (ej. Toyota, Honda, Ford)
    //
    // Los DTOs ayudan a no exponer directamente las entidades de la base de datos
    // y a controlar qué información viaja en la API.
    public record MarcaAutoDto(int Id, string Nombre);
}
