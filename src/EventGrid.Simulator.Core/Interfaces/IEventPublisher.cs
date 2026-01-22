using Azure.Messaging.EventGrid;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync(EventGridEvent[] events, string topicName, CancellationToken cancellationToken = default);
}
