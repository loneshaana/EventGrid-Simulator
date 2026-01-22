using Azure.Messaging.EventGrid;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IQueueDeliveryProvider
{
    Task DeliverAsync(EventGridEvent eventData, string queueName, CancellationToken cancellationToken = default);
}
