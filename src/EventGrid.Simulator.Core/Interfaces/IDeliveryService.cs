using Azure.Messaging.EventGrid;
using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IDeliveryService
{
    Task DeliverAsync(EventGridEvent evt, Subscription subscription, CancellationToken cancellationToken = default);
}
