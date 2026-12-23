using cinemaTickets.Models;

namespace cinemaTickets.Data.Services;

public interface IProducersService
{
    Task<IReadOnlyList<Producer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Producer entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Producer entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
