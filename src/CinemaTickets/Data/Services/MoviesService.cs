using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class MoviesService(ApplicationDbContext db, ILogger<MoviesService> logger) : IMoviesService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Movies.Include(m => m.Cinema).Include(m => m.Producer).Include(m => m.Actors_Movies!).ThenInclude(am => am.Actor).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Movie>> FilterAsync(string? searchString, CancellationToken cancellationToken = default)
    {
        IQueryable<Movie> query = _db.Movies.AsNoTracking().Include(m => m.Cinema);
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim();
            query = query.Where(m => m.Name.Contains(term) || m.Description.Contains(term));
        }
        return await query.ToListAsync(cancellationToken);
    }

    public Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Movies.Include(m => m.Cinema).Include(m => m.Producer).Include(m => m.Actors_Movies!).ThenInclude(am => am.Actor).AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task AddAsync(Movie entity, CancellationToken cancellationToken = default)
    {
        _db.Movies.Add(entity);
        await SaveAsync(cancellationToken);
    }

    public async Task UpdateAsync(Movie entity, CancellationToken cancellationToken = default)
    {
        var current = await _db.Movies.Include(m => m.Actors_Movies).SingleAsync(m => m.Id == entity.Id, cancellationToken);
        _db.Entry(current).CurrentValues.SetValues(entity);
        var selected = entity.Actors_Movies.Select(a => a.ActorId).ToHashSet();
        _db.Actors_Movies.RemoveRange(current.Actors_Movies.Where(a => !selected.Contains(a.ActorId)));
        var existing = current.Actors_Movies.Select(a => a.ActorId).ToHashSet();
        foreach (var actorId in selected.Except(existing))
        {
            current.Actors_Movies.Add(new Actor_Movie { ActorId = actorId, MovieId = entity.Id });
        }
        await SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Movies.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            logger.LogWarning("Delete requested for missing movie {Id}", id);
            return;
        }
        _db.Movies.Remove(entity);
        await SaveAsync(cancellationToken);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Movie database operation failed");
            throw;
        }
    }
}
