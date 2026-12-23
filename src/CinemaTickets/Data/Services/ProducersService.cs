using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class ProducersService(ApplicationDbContext db) : IProducersService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<Producer>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Producers.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Producers.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task AddAsync(Producer entity, CancellationToken cancellationToken = default)
    {
        _db.Producers.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Producer entity, CancellationToken cancellationToken = default)
    {
        _db.Producers.Update(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Producers.FindAsync([id], cancellationToken);
        if (entity is null) return;
        _db.Producers.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
