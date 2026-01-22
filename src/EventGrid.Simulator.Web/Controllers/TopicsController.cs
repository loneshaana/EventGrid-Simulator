using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventGrid.Simulator.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TopicsController : ControllerBase
{
    private readonly IConfigurationStore _configStore;
    private readonly ILogger<TopicsController> _logger;

    public TopicsController(IConfigurationStore configStore, ILogger<TopicsController> logger)
    {
        _configStore = configStore;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var topics = await _configStore.GetAllTopicsAsync(cancellationToken);
        return Ok(topics);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
    {
        var topic = await _configStore.GetTopicAsync(id, cancellationToken);
        if (topic == null)
        {
            return NotFound(new { error = $"Topic with id '{id}' not found" });
        }
        return Ok(topic);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Topic topic, CancellationToken cancellationToken)
    {
        try
        {
            // Ensure name starts with /topics/
            if (!topic.Name.StartsWith("/topics/"))
            {
                topic.Name = $"/topics/{topic.Name}";
            }

            topic.Id = Guid.NewGuid().ToString();
            topic.CreatedAt = DateTime.UtcNow;

            await _configStore.AddTopicAsync(topic, cancellationToken);

            _logger.LogInformation("Created topic {TopicId} ({TopicName})", topic.Id, topic.Name);

            return CreatedAtAction(nameof(Get), new { id = topic.Id }, topic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating topic");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Topic topic, CancellationToken cancellationToken)
    {
        try
        {
            var existingTopic = await _configStore.GetTopicAsync(id, cancellationToken);
            if (existingTopic == null)
            {
                return NotFound(new { error = $"Topic with id '{id}' not found" });
            }

            topic.Id = id;
            topic.CreatedAt = existingTopic.CreatedAt;

            // Ensure name starts with /topics/
            if (!topic.Name.StartsWith("/topics/"))
            {
                topic.Name = $"/topics/{topic.Name}";
            }

            await _configStore.UpdateTopicAsync(topic, cancellationToken);

            _logger.LogInformation("Updated topic {TopicId}", id);

            return Ok(topic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating topic {TopicId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        try
        {
            var topic = await _configStore.GetTopicAsync(id, cancellationToken);
            if (topic == null)
            {
                return NotFound(new { error = $"Topic with id '{id}' not found" });
            }

            // Check if there are subscriptions for this topic
            var subscriptions = await _configStore.GetSubscriptionsByTopicIdAsync(id, cancellationToken);
            if (subscriptions.Any())
            {
                return BadRequest(new
                {
                    error = $"Cannot delete topic with active subscriptions. Delete {subscriptions.Count} subscription(s) first."
                });
            }

            await _configStore.DeleteTopicAsync(id, cancellationToken);

            _logger.LogInformation("Deleted topic {TopicId}", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting topic {TopicId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
