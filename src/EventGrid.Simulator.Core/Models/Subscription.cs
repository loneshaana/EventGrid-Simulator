namespace EventGrid.Simulator.Core.Models;

public class Subscription
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string TopicId { get; set; } = string.Empty;
    public string QueueName { get; set; } = string.Empty;
    public List<string> EventTypeFilters { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool Enabled { get; set; } = true;
}
