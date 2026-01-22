using System.Text.Json;
using Azure.Messaging.EventGrid;
using Azure.Storage.Queues;
using EventGrid.Simulator.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EventGrid.Simulator.Core.Delivery;

public class AzuriteQueueDeliveryProvider : IQueueDeliveryProvider
{
    private readonly QueueServiceClient _queueServiceClient;
    private readonly ILogger<AzuriteQueueDeliveryProvider> _logger;
    private readonly bool _autoCreateQueues;
    private readonly JsonSerializerOptions _jsonOptions;

    public AzuriteQueueDeliveryProvider(
        string connectionString,
        bool autoCreateQueues,
        ILogger<AzuriteQueueDeliveryProvider> logger)
    {
        _queueServiceClient = new QueueServiceClient(connectionString);
        _autoCreateQueues = autoCreateQueues;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task DeliverAsync(EventGridEvent eventData, string queueName, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get or create queue
            var queueClient = _queueServiceClient.GetQueueClient(queueName);

            if (_autoCreateQueues)
            {
                await queueClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
                _logger.LogDebug("Queue {QueueName} created or already exists", queueName);
            }

            // Wrap event in EventGrid envelope format
            // This matches the format Azure EventGrid uses when delivering to storage queues
            var envelope = new
            {
                id = Guid.NewGuid().ToString(),
                eventType = "Microsoft.EventGrid.Event",
                subject = eventData.Subject,
                eventTime = eventData.EventTime,
                data = new
                {
                    @event = new
                    {
                        id = eventData.Id,
                        topic = eventData.Topic,
                        subject = eventData.Subject,
                        eventType = eventData.EventType,
                        eventTime = eventData.EventTime,
                        data = eventData.Data.ToObjectFromJson<object>(),
                        dataVersion = eventData.DataVersion
                    }
                }
            };

            var messageJson = JsonSerializer.Serialize(envelope, _jsonOptions);

            // Send message to queue
            await queueClient.SendMessageAsync(messageJson, cancellationToken);

            _logger.LogDebug(
                "Event {EventId} delivered to queue {QueueName}",
                eventData.Id, queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to deliver event {EventId} to queue {QueueName}",
                eventData.Id, queueName);
            throw;
        }
    }
}
