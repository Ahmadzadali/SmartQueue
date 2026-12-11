namespace SmartQueue.Application.DTOs;

public record QueueDetailsResponseDto(
    int Id,
    string Name,
    string Status,
    DateTime CreatedAt,
    int? PositionInQueue
);