using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IEventHistoryStore
{
    Task AddEventAsync(EventEnvelope eventEnvelope, CancellationToken cancellationToken = default);
    Task<List<EventEnvelope>> GetRecentEventsAsync(int count = 100, CancellationToken cancellationToken = default);
    Task<EventEnvelope?> GetEventByIdAsync(string id, CancellationToken cancellationToken = default);
    Task ClearHistoryAsync(CancellationToken cancellationToken = default);
}
