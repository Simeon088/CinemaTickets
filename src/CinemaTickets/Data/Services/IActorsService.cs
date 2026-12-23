using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public interface IActorsService
{
    Task<IReadOnlyList<Actor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Actor entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Actor entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
