namespace EventGrid.Simulator.Core.Models;

public class SimulatorConfiguration
{
    public List<Topic> Topics { get; set; } = new();
    public List<Subscription> Subscriptions { get; set; } = new();
    public SimulatorSettings Settings { get; set; } = new();
}
