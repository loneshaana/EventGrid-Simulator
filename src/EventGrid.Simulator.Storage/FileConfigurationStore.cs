using System.Text.Json;
using EventGrid.Simulator.Core.Interfaces;
using EventGrid.Simulator.Core.Models;

namespace EventGrid.Simulator.Storage;

public class FileConfigurationStore : IConfigurationStore
{
    private readonly string _configFilePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions;

    public FileConfigurationStore(string configFilePath)
    {
        _configFilePath = configFilePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Ensure directory exists
        var directory = Path.GetDirectoryName(_configFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public async Task<SimulatorConfiguration> LoadAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(_configFilePath))
            {
                var defaultConfig = new SimulatorConfiguration();
                await SaveInternalAsync(defaultConfig, cancellationToken);
                return defaultConfig;
            }

            var json = await File.ReadAllTextAsync(_configFilePath, cancellationToken);
            return JsonSerializer.Deserialize<SimulatorConfiguration>(json, _jsonOptions)
                ?? new SimulatorConfiguration();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(SimulatorConfiguration configuration, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            // Backup existing file
            if (File.Exists(_configFilePath))
            {
                var backupPath = $"{_configFilePath}.backup";
                File.Copy(_configFilePath, backupPath, overwrite: true);
            }

            await SaveInternalAsync(configuration, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task SaveInternalAsync(SimulatorConfiguration configuration, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(configuration, _jsonOptions);
        await File.WriteAllTextAsync(_configFilePath, json, cancellationToken);
    }

    public async Task<Topic?> GetTopicAsync(string id, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Topics.FirstOrDefault(t => t.Id == id);
    }

    public async Task<List<Topic>> GetAllTopicsAsync(CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Topics;
    }

    public async Task AddTopicAsync(Topic topic, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        config.Topics.Add(topic);
        await SaveAsync(config, cancellationToken);
    }

    public async Task UpdateTopicAsync(Topic topic, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        var existingTopic = config.Topics.FirstOrDefault(t => t.Id == topic.Id);
        if (existingTopic != null)
        {
            config.Topics.Remove(existingTopic);
            config.Topics.Add(topic);
            await SaveAsync(config, cancellationToken);
        }
    }

    public async Task DeleteTopicAsync(string id, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        var topic = config.Topics.FirstOrDefault(t => t.Id == id);
        if (topic != null)
        {
            config.Topics.Remove(topic);
            await SaveAsync(config, cancellationToken);
        }
    }

    public async Task<Subscription?> GetSubscriptionAsync(string id, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Subscriptions.FirstOrDefault(s => s.Id == id);
    }

    public async Task<List<Subscription>> GetAllSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Subscriptions;
    }

    public async Task<List<Subscription>> GetSubscriptionsByTopicIdAsync(string topicId, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Subscriptions.Where(s => s.TopicId == topicId && s.Enabled).ToList();
    }

    public async Task AddSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        config.Subscriptions.Add(subscription);
        await SaveAsync(config, cancellationToken);
    }

    public async Task UpdateSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        var existingSubscription = config.Subscriptions.FirstOrDefault(s => s.Id == subscription.Id);
        if (existingSubscription != null)
        {
            config.Subscriptions.Remove(existingSubscription);
            config.Subscriptions.Add(subscription);
            await SaveAsync(config, cancellationToken);
        }
    }

    public async Task DeleteSubscriptionAsync(string id, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        var subscription = config.Subscriptions.FirstOrDefault(s => s.Id == id);
        if (subscription != null)
        {
            config.Subscriptions.Remove(subscription);
            await SaveAsync(config, cancellationToken);
        }
    }

    public async Task<SimulatorSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        return config.Settings;
    }

    public async Task UpdateSettingsAsync(SimulatorSettings settings, CancellationToken cancellationToken = default)
    {
        var config = await LoadAsync(cancellationToken);
        config.Settings = settings;
        await SaveAsync(config, cancellationToken);
    }
}
