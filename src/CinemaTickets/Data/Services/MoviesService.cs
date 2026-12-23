using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class MoviesService(ApplicationDbContext db) : IMoviesService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Movies.Include(m => m.Cinema).Include(m => m.Producer).Include(m => m.Actors_Movies!).ThenInclude(am => am.Actor).AsNoTracking().ToListAsync(cancellationToken);

    public Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Movies.Include(m => m.Cinema).Include(m => m.Producer).Include(m => m.Actors_Movies!).ThenInclude(am => am.Actor).AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task AddAsync(Movie entity, CancellationToken cancellationToken = default)
    {
        _db.Movies.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Movie entity, CancellationToken cancellationToken = default)
    {
        _db.Movies.Update(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Movies.FindAsync([id], cancellationToken);
        if (entity is null) return;
        _db.Movies.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
