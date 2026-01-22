using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EventGrid.Simulator.Core.Services;

public class EventPublisher : IEventPublisher
{
    private readonly IEventRouter _router;
    private readonly IConfigurationStore _configStore;
    private readonly ILogger<EventPublisher> _logger;

    public EventPublisher(
        IEventRouter router,
        IConfigurationStore configStore,
        ILogger<EventPublisher> logger)
    {
        _router = router;
        _configStore = configStore;
        _logger = logger;
    }

    public async Task PublishAsync(EventGridEvent[] events, string topicName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Publishing {EventCount} events to topic {TopicName}",
            events.Length, topicName);

        // Normalize topic name by removing /topics/ prefix if present
        var normalizedTopicName = topicName.StartsWith("/topics/")
            ? topicName.Substring("/topics/".Length)
            : topicName;

        // Find topic by name (match both with and without prefix)
        var topics = await _configStore.GetAllTopicsAsync(cancellationToken);
        var topic = topics.FirstOrDefault(t =>
            t.Name == normalizedTopicName ||
            t.Name == topicName ||
            t.Name == $"/topics/{normalizedTopicName}");

        if (topic == null)
        {
            _logger.LogError("Topic {TopicName} not found", topicName);
            throw new InvalidOperationException($"Topic '{topicName}' not found");
        }

        // Validate events
        foreach (var evt in events)
        {
            ValidateEvent(evt);
        }

        // Route to subscriptions
        await _router.RouteAsync(events, topic.Id, cancellationToken);

        _logger.LogInformation(
            "Successfully published {EventCount} events to topic {TopicName}",
            events.Length, topicName);
    }

    private void ValidateEvent(EventGridEvent evt)
    {
        if (string.IsNullOrEmpty(evt.Id))
        {
            throw new ArgumentException("Event Id is required");
        }

        if (string.IsNullOrEmpty(evt.EventType))
        {
            throw new ArgumentException("Event EventType is required");
        }

        if (string.IsNullOrEmpty(evt.Subject))
        {
            throw new ArgumentException("Event Subject is required");
        }
    }
}
