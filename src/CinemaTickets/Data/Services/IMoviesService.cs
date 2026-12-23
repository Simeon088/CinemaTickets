using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public interface IMoviesService
{
    Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Movie entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Movie entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
