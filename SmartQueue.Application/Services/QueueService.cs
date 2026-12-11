using SmartQueue.Application.DTOs;
using SmartQueue.Application.Exceptions;
using SmartQueue.Application.Interfaces;
using SmartQueue.Domain.Entities;
using SmartQueue.Domain.Enums;

namespace SmartQueue.Application.Services;

public class QueueService : IQueueService
{
    private readonly IQueueRepository _queueRepository;
    private readonly IUnitOfWork _unitOfWork;

    public QueueService(IQueueRepository queueRepository, IUnitOfWork unitOfWork)
    {
        _queueRepository = queueRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<QueueItemResponseDto> EnqueueAsync(EnqueueRequestDto request, CancellationToken cancellationToken = default)
    {
        var item = new QueueItem(request.Name);

        await _queueRepository.AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(item);
    }

    public async Task<IReadOnlyList<QueueItemResponseDto>> GetWaitingQueueAsync(CancellationToken cancellationToken = default)
    {
        var items = await _queueRepository.GetWaitingQueueAsync(cancellationToken);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<QueueDetailsResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _queueRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"ID-si {id} olan müştəri tapılmadı.");

        int? position = null;
        if (item.Status == QueueStatus.Waiting)
        {
            position = await _queueRepository.GetWaitingPositionAsync(id, cancellationToken);
        }

        return new QueueDetailsResponseDto(
            item.Id,
            item.Name,
            item.Status.ToString(),
            item.CreatedAt,
            position
        );
    }

    public async Task<QueueItemResponseDto> CallNextAsync(CancellationToken cancellationToken = default)
    {
        var nextCustomer = await _queueRepository.DequeueNextWithLockAsync(cancellationToken)
            ?? throw new NotFoundException("Hazırda növbədə gözləyən müştəri yoxdur.");

        return MapToResponse(nextCustomer);
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _queueRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"ID-si {id} olan müştəri tapılmadı.");

        item.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static QueueItemResponseDto MapToResponse(QueueItem item)
    {
        return new QueueItemResponseDto(
            item.Id,
            item.Name,
            item.Status.ToString(),
            item.CreatedAt
        );
    }
}