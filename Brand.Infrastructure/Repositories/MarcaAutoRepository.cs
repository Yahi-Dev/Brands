using Brand.Domain.Abstractions.Repositories;
using Brand.Domain.Entities;
using Brand.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Brand.Infrastructure.Repositories;

public class MarcaAutoRepository(AppDbContext db) : IMarcaAutoRepository
{
    public async Task<IReadOnlyList<MarcaAuto>> GetAllAsync(CancellationToken ct = default)
        => await db.MarcasAutos.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .ToListAsync(ct);

    public async Task<MarcaAuto?> GetByIdAsync(int id, CancellationToken ct = default)
        => await db.MarcasAutos.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<bool> ExistsByNameAsync(string nombre, CancellationToken ct = default)
        => await db.MarcasAutos.AsNoTracking()
            .AnyAsync(x => x.Nombre == nombre, ct);

    public async Task<MarcaAuto> AddAsync(MarcaAuto entity, CancellationToken ct = default)
    {
        await db.MarcasAutos.AddAsync(entity, ct);
        return entity;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
