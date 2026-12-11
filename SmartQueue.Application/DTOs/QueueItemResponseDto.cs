namespace SmartQueue.Application.DTOs;
public record QueueItemResponseDto(
    int Id,
    string Name,
    string Status,
    DateTime CreatedAt
);
