using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public class EntityService<T>(ApplicationDbContext db, ILogger logger) : IEntityService<T> where T : class
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _db.Set<T>().AsNoTracking().ToListAsync(cancellationToken);

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        _db.Set<T>().Add(entity);
        await SaveAsync(cancellationToken);
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _db.Set<T>().Update(entity);
        await SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Set<T>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            logger.LogWarning("Delete requested for missing {EntityType} {Id}", typeof(T).Name, id);
            return;
        }
        _db.Set<T>().Remove(entity);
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
            logger.LogError(exception, "Database operation failed for {EntityType}", typeof(T).Name);
            throw;
        }
    }
}
