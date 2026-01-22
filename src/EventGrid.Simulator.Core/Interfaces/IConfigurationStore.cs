using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Core.Interfaces;

public interface IConfigurationStore
{
    Task<SimulatorConfiguration> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(SimulatorConfiguration configuration, CancellationToken cancellationToken = default);
    Task<Topic?> GetTopicAsync(string id, CancellationToken cancellationToken = default);
    Task<List<Topic>> GetAllTopicsAsync(CancellationToken cancellationToken = default);
    Task AddTopicAsync(Topic topic, CancellationToken cancellationToken = default);
    Task UpdateTopicAsync(Topic topic, CancellationToken cancellationToken = default);
    Task DeleteTopicAsync(string id, CancellationToken cancellationToken = default);

    Task<Subscription?> GetSubscriptionAsync(string id, CancellationToken cancellationToken = default);
    Task<List<Subscription>> GetAllSubscriptionsAsync(CancellationToken cancellationToken = default);
    Task<List<Subscription>> GetSubscriptionsByTopicIdAsync(string topicId, CancellationToken cancellationToken = default);
    Task AddSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task UpdateSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task DeleteSubscriptionAsync(string id, CancellationToken cancellationToken = default);

    Task<SimulatorSettings> GetSettingsAsync(CancellationToken cancellationToken = default);
    Task UpdateSettingsAsync(SimulatorSettings settings, CancellationToken cancellationToken = default);
}
