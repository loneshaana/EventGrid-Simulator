using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace EventGrid.Simulator.Core.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IQueueDeliveryProvider _queueProvider;
    private readonly ILogger<DeliveryService> _logger;
    private readonly ResiliencePipeline _retryPipeline;

    public DeliveryService(
        IQueueDeliveryProvider queueProvider,
        ILogger<DeliveryService> logger,
        IConfigurationStore configStore)
    {
        _queueProvider = queueProvider;
        _logger = logger;

        // Create retry pipeline with exponential backoff
        _retryPipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(1),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                OnRetry = args =>
                {
                    _logger.LogWarning(
                        "Retry attempt {AttemptNumber} after {Delay}ms due to {Exception}",
                        args.AttemptNumber,
                        args.RetryDelay.TotalMilliseconds,
                        args.Outcome.Exception?.Message);
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    public async Task DeliverAsync(EventGridEvent evt, Subscription subscription, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Delivering event {EventId} (type: {EventType}) to queue {QueueName}",
                evt.Id, evt.EventType, subscription.QueueName);

            await _retryPipeline.ExecuteAsync(async ct =>
            {
                await _queueProvider.DeliverAsync(evt, subscription.QueueName, ct);
            }, cancellationToken);

            _logger.LogInformation(
                "Successfully delivered event {EventId} to queue {QueueName}",
                evt.Id, subscription.QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to deliver event {EventId} to queue {QueueName} after retries",
                evt.Id, subscription.QueueName);
            throw;
        }
    }
}
