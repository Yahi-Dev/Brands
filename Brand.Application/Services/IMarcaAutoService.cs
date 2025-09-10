using Brand.Domain.Entities;

namespace Brand.Application.Services;

public interface IMarcaAutoService
{
    Task<IReadOnlyList<MarcaAuto>> GetAllAsync(CancellationToken ct = default);
    Task<MarcaAuto> CreateAsync(string nombre, CancellationToken ct = default);
}
