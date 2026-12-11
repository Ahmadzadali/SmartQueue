using Microsoft.EntityFrameworkCore;
using SmartQueue.Application.Interfaces;
using SmartQueue.Domain.Entities;
using SmartQueue.Domain.Enums;
using SmartQueue.Infrastructure.Persistence;

namespace SmartQueue.Infrastructure.Repositories;

public class QueueRepository : IQueueRepository
{
    private readonly AppDbContext _context;

    public QueueRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(QueueItem item, CancellationToken cancellationToken = default)
    {
        await _context.QueueItems.AddAsync(item, cancellationToken);
    }

    public async Task<QueueItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.QueueItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<QueueItem>> GetWaitingQueueAsync(CancellationToken cancellationToken = default)
    {
        return await _context.QueueItems
            .AsNoTracking()
            .Where(x => x.Status == QueueStatus.Waiting)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetWaitingPositionAsync(int id, CancellationToken cancellationToken = default)
    {
        var target = await _context.QueueItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.Status == QueueStatus.Waiting, cancellationToken);

        if (target is null)
            return 0;

        var aheadCount = await _context.QueueItems
            .AsNoTracking()
            .CountAsync(x => x.Status == QueueStatus.Waiting && x.Id <= target.Id, cancellationToken);

        return aheadCount; // 1-ci, 2-ci, 3-cü...
    }

    public async Task<QueueItem?> DequeueNextWithLockAsync(CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        // Əgər hazırda xidmət göstərilən (Serving) müştəri varsa, onu Completed edək
        var currentServing = await _context.QueueItems
            .FirstOrDefaultAsync(x => x.Status == QueueStatus.Serving, cancellationToken);

        currentServing?.MarkAsCompleted();

        // PostgreSQL row-level lock ilə ən birinci gözləyən müştərini götür
        var nextItem = await _context.QueueItems
            .FromSqlInterpolated($@"
                SELECT *
                FROM queue_items
                WHERE status = {QueueStatus.Waiting.ToString()}
                ORDER BY id ASC
                LIMIT 1
                FOR UPDATE SKIP LOCKED")
            .FirstOrDefaultAsync(cancellationToken);

        if (nextItem is null)
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        nextItem.MarkAsServing();

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return nextItem;
    }
}