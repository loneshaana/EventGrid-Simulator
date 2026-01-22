using Azure.Messaging.EventGrid;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IEventRouter
{
    Task RouteAsync(EventGridEvent[] events, string topicId, CancellationToken cancellationToken = default);
}
