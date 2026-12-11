using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartQueue.Domain.Entities;
using SmartQueue.Domain.Enums;

namespace SmartQueue.Infrastructure.Persistence.Configurations;

public class QueueItemConfiguration : IEntityTypeConfiguration<QueueItem>
{
    public void Configure(EntityTypeBuilder<QueueItem> builder)
    {
        builder.ToTable("queue_items");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.ServedAt)
            .HasColumnName("served_at");

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at");

        // Növbə sorğularını və sıralamanı sürətləndirmək üçün index
        builder.HasIndex(x => new { x.Status, x.Id })
            .HasDatabaseName("ix_queue_items_status_id");
    }
}