using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public interface ICinemasService
{
    Task<IReadOnlyList<Cinema>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Cinema entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Cinema entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
