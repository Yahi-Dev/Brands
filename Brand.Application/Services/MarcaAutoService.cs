using Brand.Domain.Abstractions.Repositories;
using Brand.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Brand.Application.Services;

public class MarcaAutoService(
    IMarcaAutoRepository repository,
    ILogger<MarcaAutoService> logger
) : IMarcaAutoService
{
    public async Task<IReadOnlyList<MarcaAuto>> GetAllAsync(CancellationToken ct = default)
    {
        logger.LogInformation("Service: obteniendo todas las marcas...");
        var items = await repository.GetAllAsync(ct);
        return items;
    }

    public async Task<MarcaAuto> CreateAsync(string nombre, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

        var exists = await repository.ExistsByNameAsync(nombre, ct);
        if (exists)
            throw new InvalidOperationException($"Ya existe la marca '{nombre}'.");

        var entity = new MarcaAuto { Nombre = nombre.Trim() };
        await repository.AddAsync(entity, ct);
        await repository.SaveChangesAsync(ct);

        return entity;
    }
}
