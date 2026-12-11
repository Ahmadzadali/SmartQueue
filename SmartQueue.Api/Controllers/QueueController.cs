using Microsoft.AspNetCore.Mvc;
using SmartQueue.Application.DTOs;
using SmartQueue.Application.Interfaces;

namespace SmartQueue.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    /// <summary>
    /// Müştərini növbəyə əlavə edir.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(QueueItemResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<QueueItemResponseDto>> Enqueue(
        [FromBody] EnqueueRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _queueService.EnqueueAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Hazırda gözləyən (Waiting) müştəriləri sıra ilə göstərir.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<QueueItemResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<QueueItemResponseDto>>> GetWaitingQueue(
        CancellationToken cancellationToken)
    {
        var items = await _queueService.GetWaitingQueueAsync(cancellationToken);
        return Ok(items);
    }

    /// <summary>
    /// Müştərinin məlumatını və növbədəki yerini göstərir.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(QueueDetailsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QueueDetailsResponseDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var item = await _queueService.GetByIdAsync(id, cancellationToken);
        return Ok(item);
    }

    /// <summary>
    /// Növbəti müştərini çağırır (eyni anda gələn sorğularda lock ilə qorunur).
    /// </summary>
    [HttpPost("next")]
    [ProducesResponseType(typeof(QueueItemResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QueueItemResponseDto>> CallNext(CancellationToken cancellationToken)
    {
        var nextCustomer = await _queueService.CallNextAsync(cancellationToken);
        return Ok(nextCustomer);
    }

    /// <summary>
    /// Müştərini növbədən silir / ləğv edir.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        await _queueService.RemoveAsync(id, cancellationToken);
        return NoContent();
    }
}