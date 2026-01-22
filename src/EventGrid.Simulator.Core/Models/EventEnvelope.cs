using Azure.Messaging.EventGrid;

namespace EventGrid.Simulator.Core.Models;

public class EventEnvelope
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public EventGridEvent Event { get; set; } = null!;
    public List<string> MatchedSubscriptions { get; set; } = new();
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;
    public string? ErrorMessage { get; set; }
}
