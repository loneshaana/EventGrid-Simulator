namespace EventGrid.Simulator.Core.Models;

public class SimulatorSettings
{
    public string AzuriteConnectionString { get; set; } = "UseDevelopmentStorage=true";
    public int MaxEventHistory { get; set; } = 1000;
    public bool AutoCreateQueues { get; set; } = true;
    public int MaxRetries { get; set; } = 3;
    public int InitialRetryDelaySeconds { get; set; } = 1;
}
