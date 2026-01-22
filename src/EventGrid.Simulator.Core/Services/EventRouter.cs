using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;
using Microsoft.Extensions.Logging;

namespace EventGrid.Simulator.Core.Services;

public class EventRouter : IEventRouter
{
    private readonly IConfigurationStore _configStore;
    private readonly SubscriptionFilter _filter;
    private readonly IDeliveryService _deliveryService;
    private readonly IEventHistoryStore _eventHistoryStore;
    private readonly ILogger<EventRouter> _logger;

    public EventRouter(
        IConfigurationStore configStore,
        SubscriptionFilter filter,
        IDeliveryService deliveryService,
        IEventHistoryStore eventHistoryStore,
        ILogger<EventRouter> logger)
    {
        _configStore = configStore;
        _filter = filter;
        _deliveryService = deliveryService;
        _eventHistoryStore = eventHistoryStore;
        _logger = logger;
    }

    public async Task RouteAsync(EventGridEvent[] events, string topicId, CancellationToken cancellationToken = default)
    {
        var subscriptions = await _configStore.GetSubscriptionsByTopicIdAsync(topicId, cancellationToken);

        _logger.LogInformation(
            "Routing {EventCount} events for topic {TopicId} to {SubscriptionCount} subscriptions",
            events.Length, topicId, subscriptions.Count);

        foreach (var evt in events)
        {
            var matchedSubs = subscriptions.Where(sub => _filter.Matches(evt, sub)).ToList();

            // Create event envelope for history
            var envelope = new EventEnvelope
            {
                Id = Guid.NewGuid().ToString(),
                ReceivedAt = DateTime.UtcNow,
                Event = evt,
                MatchedSubscriptions = matchedSubs.Select(s => s.Name).ToList(),
                Status = DeliveryStatus.Pending
            };

            try
            {
                var deliveryTasks = matchedSubs
                    .Select(sub =>
                    {
                        _logger.LogDebug(
                            "Event {EventId} (type: {EventType}) matched subscription {SubscriptionId} ({SubscriptionName})",
                            evt.Id, evt.EventType, sub.Id, sub.Name);
                        return _deliveryService.DeliverAsync(evt, sub, cancellationToken);
                    })
                    .ToList();

                if (deliveryTasks.Any())
                {
                    await Task.WhenAll(deliveryTasks);
                    envelope.Status = DeliveryStatus.Delivered;
                }
                else
                {
                    _logger.LogWarning(
                        "Event {EventId} (type: {EventType}) did not match any subscriptions",
                        evt.Id, evt.EventType);
                    envelope.Status = DeliveryStatus.Delivered; // No subscriptions, but event was processed
                }
            }
            catch (Exception ex)
            {
                envelope.Status = DeliveryStatus.Failed;
                envelope.ErrorMessage = ex.Message;
                _logger.LogError(ex, "Failed to deliver event {EventId}", evt.Id);
            }

            // Log to history
            await _eventHistoryStore.AddEventAsync(envelope, cancellationToken);
        }
    }
}
