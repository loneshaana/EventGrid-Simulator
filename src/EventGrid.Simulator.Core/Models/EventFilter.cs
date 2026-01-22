namespace EventGrid.Simulator.Core.Models;

public class EventFilter
{
    public List<string> IncludedEventTypes { get; set; } = new();
    public List<string> ExcludedEventTypes { get; set; } = new();
    public string? SubjectBeginsWith { get; set; }
    public string? SubjectEndsWith { get; set; }
}
