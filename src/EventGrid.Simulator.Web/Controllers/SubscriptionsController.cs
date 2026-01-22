using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventGrid.Simulator.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly IConfigurationStore _configStore;
    private readonly ILogger<SubscriptionsController> _logger;

    public SubscriptionsController(IConfigurationStore configStore, ILogger<SubscriptionsController> logger)
    {
        _configStore = configStore;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var subscriptions = await _configStore.GetAllSubscriptionsAsync(cancellationToken);
        return Ok(subscriptions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
    {
        var subscription = await _configStore.GetSubscriptionAsync(id, cancellationToken);
        if (subscription == null)
        {
            return NotFound(new { error = $"Subscription with id '{id}' not found" });
        }
        return Ok(subscription);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Subscription subscription, CancellationToken cancellationToken)
    {
        try
        {
            // Verify topic exists
            var topic = await _configStore.GetTopicAsync(subscription.TopicId, cancellationToken);
            if (topic == null)
            {
                return BadRequest(new { error = $"Topic with id '{subscription.TopicId}' not found" });
            }

            subscription.Id = Guid.NewGuid().ToString();
            subscription.CreatedAt = DateTime.UtcNow;

            await _configStore.AddSubscriptionAsync(subscription, cancellationToken);

            _logger.LogInformation(
                "Created subscription {SubscriptionId} ({SubscriptionName}) for topic {TopicId}",
                subscription.Id, subscription.Name, subscription.TopicId);

            return CreatedAtAction(nameof(Get), new { id = subscription.Id }, subscription);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating subscription");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Subscription subscription, CancellationToken cancellationToken)
    {
        try
        {
            var existingSubscription = await _configStore.GetSubscriptionAsync(id, cancellationToken);
            if (existingSubscription == null)
            {
                return NotFound(new { error = $"Subscription with id '{id}' not found" });
            }

            // Verify topic exists
            var topic = await _configStore.GetTopicAsync(subscription.TopicId, cancellationToken);
            if (topic == null)
            {
                return BadRequest(new { error = $"Topic with id '{subscription.TopicId}' not found" });
            }

            subscription.Id = id;
            subscription.CreatedAt = existingSubscription.CreatedAt;

            await _configStore.UpdateSubscriptionAsync(subscription, cancellationToken);

            _logger.LogInformation("Updated subscription {SubscriptionId}", id);

            return Ok(subscription);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating subscription {SubscriptionId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        try
        {
            var subscription = await _configStore.GetSubscriptionAsync(id, cancellationToken);
            if (subscription == null)
            {
                return NotFound(new { error = $"Subscription with id '{id}' not found" });
            }

            await _configStore.DeleteSubscriptionAsync(id, cancellationToken);

            _logger.LogInformation("Deleted subscription {SubscriptionId}", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting subscription {SubscriptionId}", id);
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}
