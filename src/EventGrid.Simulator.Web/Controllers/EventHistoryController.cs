using EventGrid.Simulator.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventGrid.Simulator.Web.Controllers;

[ApiController]
[Route("api/events")]
public class EventHistoryController : ControllerBase
{
    private readonly IEventHistoryStore _eventHistoryStore;
    private readonly ILogger<EventHistoryController> _logger;

    public EventHistoryController(IEventHistoryStore eventHistoryStore, ILogger<EventHistoryController> logger)
    {
        _eventHistoryStore = eventHistoryStore;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecentEvents([FromQuery] int count = 100, CancellationToken cancellationToken = default)
    {
        try
        {
            var events = await _eventHistoryStore.GetRecentEventsAsync(count, cancellationToken);
            return Ok(events);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching event history");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEvent(string id, CancellationToken cancellationToken)
    {
        try
        {
            var eventEnvelope = await _eventHistoryStore.GetEventByIdAsync(id, cancellationToken);
            if (eventEnvelope == null)
            {
                return NotFound(new { error = $"Event with id '{id}' not found" });
            }
            return Ok(eventEnvelope);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching event {EventId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete]
    public async Task<IActionResult> ClearHistory(CancellationToken cancellationToken)
    {
        try
        {
            await _eventHistoryStore.ClearHistoryAsync(cancellationToken);
            _logger.LogInformation("Event history cleared");
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing event history");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
