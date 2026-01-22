using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventGrid.Simulator.Web.Controllers;

[ApiController]
[Route("topics/{topicName}/api")]
public class EventsController : ControllerBase
{
    private readonly IEventPublisher _publisher;
    private readonly ILogger<EventsController> _logger;

    public EventsController(IEventPublisher publisher, ILogger<EventsController> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    [HttpPost("events")]
    public async Task<IActionResult> PublishEvents(
        string topicName,
        [FromBody] EventGridEvent[] events,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Received {EventCount} events for topic {TopicName}",
                events.Length, topicName);

            // Prepend /topics/ to match the expected format
            var fullTopicName = topicName.StartsWith("/topics/")
                ? topicName
                : $"/topics/{topicName}";

            await _publisher.PublishAsync(events, fullTopicName, cancellationToken);

            return Ok();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("Topic {TopicName} not found", topicName);
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid event: {Error}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing events to topic {TopicName}", topicName);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
