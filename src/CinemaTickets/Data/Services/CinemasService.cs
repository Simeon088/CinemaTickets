using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class CinemasService(ApplicationDbContext db) : ICinemasService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<Cinema>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Cinemas.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Cinemas.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task AddAsync(Cinema entity, CancellationToken cancellationToken = default)
    {
        _db.Cinemas.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Cinema entity, CancellationToken cancellationToken = default)
    {
        _db.Cinemas.Update(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Cinemas.FindAsync([id], cancellationToken);
        if (entity is null) return;
        _db.Cinemas.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
