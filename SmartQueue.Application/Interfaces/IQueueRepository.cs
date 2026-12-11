using SmartQueue.Domain.Entities;

namespace SmartQueue.Application.Interfaces;

public interface IQueueRepository
{
    Task AddAsync(QueueItem item, CancellationToken cancellationToken = default);
    Task<QueueItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QueueItem>> GetWaitingQueueAsync(CancellationToken cancellationToken = default);
    Task<int> GetWaitingPositionAsync(int id, CancellationToken cancellationToken = default);

    // Concurrency-safe əməliyyat: Eyni anda gələn sorğularda növbəti müştərini lock ilə çağırır
    Task<QueueItem?> DequeueNextWithLockAsync(CancellationToken cancellationToken = default);
}
