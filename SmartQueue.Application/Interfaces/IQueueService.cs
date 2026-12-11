using SmartQueue.Application.DTOs;

namespace SmartQueue.Application.Interfaces;

public interface IQueueService
{
    Task<QueueItemResponseDto> EnqueueAsync(EnqueueRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QueueItemResponseDto>> GetWaitingQueueAsync(CancellationToken cancellationToken = default);
    Task<QueueDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<QueueItemResponseDto> CallNextAsync(CancellationToken cancellationToken = default);
    Task RemoveAsync(int id, CancellationToken cancellationToken = default);
}