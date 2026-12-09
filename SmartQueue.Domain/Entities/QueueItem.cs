using SmartQueue.Domain.Common;
using SmartQueue.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartQueue.Domain.Entities;
public class QueueItem : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public QueueStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ServedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private QueueItem() { } 

    public QueueItem(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Müştəri adı boş ola bilməz.", nameof(name));

        Name = name.Trim();
        Status = QueueStatus.Waiting;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsServing()
    {
        if (Status != QueueStatus.Waiting)
            throw new InvalidOperationException("Yalnız gözləyən (Waiting) müştəri çağırıla bilər.");

        Status = QueueStatus.Serving;
        ServedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        if (Status is QueueStatus.Completed or QueueStatus.Cancelled)
            return;

        Status = QueueStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == QueueStatus.Completed)
            throw new InvalidOperationException("Tamamlanmış növbə ləğv edilə bilməz.");

        Status = QueueStatus.Cancelled;
    }
}