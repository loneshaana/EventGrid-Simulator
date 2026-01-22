using System.Collections.Concurrent;
using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Core.Services;

public class InMemoryEventHistoryStore : IEventHistoryStore
{
    private readonly ConcurrentQueue<EventEnvelope> _events = new();
    private readonly ConcurrentDictionary<string, EventEnvelope> _eventsById = new();
    private readonly int _maxEvents;

    public InMemoryEventHistoryStore(int maxEvents = 1000)
    {
        _maxEvents = maxEvents;
    }

    public Task AddEventAsync(EventEnvelope eventEnvelope, CancellationToken cancellationToken = default)
    {
        _events.Enqueue(eventEnvelope);
        _eventsById[eventEnvelope.Id] = eventEnvelope;

        // Trim if exceeds max
        while (_events.Count > _maxEvents)
        {
            if (_events.TryDequeue(out var oldEvent))
            {
                _eventsById.TryRemove(oldEvent.Id, out _);
            }
        }

        return Task.CompletedTask;
    }

    public Task<List<EventEnvelope>> GetRecentEventsAsync(int count = 100, CancellationToken cancellationToken = default)
    {
        var recentEvents = _events
            .Reverse()
            .Take(count)
            .ToList();

        return Task.FromResult(recentEvents);
    }

    public Task<EventEnvelope?> GetEventByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        _eventsById.TryGetValue(id, out var eventEnvelope);
        return Task.FromResult(eventEnvelope);
    }

    public Task ClearHistoryAsync(CancellationToken cancellationToken = default)
    {
        _events.Clear();
        _eventsById.Clear();
        return Task.CompletedTask;
    }
}
