using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class ActorsService(ApplicationDbContext db) : IActorsService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<Actor>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Actors.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Actors.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task AddAsync(Actor entity, CancellationToken cancellationToken = default)
    {
        _db.Actors.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Actor entity, CancellationToken cancellationToken = default)
    {
        _db.Actors.Update(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Actors.FindAsync([id], cancellationToken);
        if (entity is null) return;
        _db.Actors.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
