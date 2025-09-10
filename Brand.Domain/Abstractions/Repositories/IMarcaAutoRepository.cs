namespace Brand.Domain.Abstractions.Repositories;

using Brand.Domain.Entities;

public interface IMarcaAutoRepository
{
    Task<IReadOnlyList<MarcaAuto>> GetAllAsync(CancellationToken ct = default);
    Task<MarcaAuto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string nombre, CancellationToken ct = default);
    Task<MarcaAuto> AddAsync(MarcaAuto entity, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
