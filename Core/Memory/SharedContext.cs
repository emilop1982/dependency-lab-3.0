using System.Collections.Concurrent;

namespace ResearchAutomation.Agents.Core.Memory;

/// <summary>
/// Thread-safe implementation of shared context for inter-agent data sharing
/// </summary>
public class SharedContext : ISharedContext
{
    private readonly ILogger<SharedContext> _logger;
    private readonly ConcurrentDictionary<string, ContextEntry> _storage;
    private readonly ConcurrentDictionary<string, List<ContextSubscription>> _subscriptions;
    private readonly ConcurrentDictionary<string, ISharedContext> _scopes;
    private readonly Timer _expirationTimer;
    private readonly object _subscriptionLock = new object();

    public SharedContext(ILogger<SharedContext> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _storage = new ConcurrentDictionary<string, ContextEntry>();
        _subscriptions = new ConcurrentDictionary<string, List<ContextSubscription>>();
        _scopes = new ConcurrentDictionary<string, ISharedContext>();

        // Setup timer to clean up expired entries every minute
        _expirationTimer = new Timer(
            CleanupExpiredEntries,
            null,
            TimeSpan.FromMinutes(1),
            TimeSpan.FromMinutes(1)
        );
    }

    public void Set<T>(string key, T value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or empty", nameof(key));

        var entry = new ContextEntry
        {
            Value = value,
            Type = typeof(T),
            Timestamp = DateTime.UtcNow,
            ExpiresAt = null
        };

        _storage[key] = entry;

        _logger.LogDebug("Set key {Key} with type {Type}", key, typeof(T).Name);

        // Notify subscribers
        NotifySubscribers(key, value);
    }

    public T? Get<T>(string key)
    {
        if (TryGet<T>(key, out var value))
        {
            return value;
        }

        return default;
    }

    public bool TryGet<T>(string key, out T? value)
    {
        value = default;

        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (!_storage.TryGetValue(key, out var entry))
            return false;

        // Check if expired
        if (entry.ExpiresAt.HasValue && entry.ExpiresAt.Value < DateTime.UtcNow)
        {
            _storage.TryRemove(key, out _);
            _logger.LogDebug("Key {Key} has expired", key);
            return false;
        }

        // Try to cast to the requested type
        if (entry.Value is T typedValue)
        {
            value = typedValue;
            return true;
        }

        // Try to convert
        try
        {
            value = (T)Convert.ChangeType(entry.Value, typeof(T));
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to convert key {Key} from {FromType} to {ToType}",
                key, entry.Type.Name, typeof(T).Name
            );
            return false;
        }
    }

    public bool ContainsKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (!_storage.TryGetValue(key, out var entry))
            return false;

        // Check if expired
        if (entry.ExpiresAt.HasValue && entry.ExpiresAt.Value < DateTime.UtcNow)
        {
            _storage.TryRemove(key, out _);
            return false;
        }

        return true;
    }

    public bool Remove(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        var removed = _storage.TryRemove(key, out _);
        if (removed)
        {
            _logger.LogDebug("Removed key {Key}", key);
            NotifySubscribers(key, null);
        }

        return removed;
    }

    public void Clear()
    {
        var keys = _storage.Keys.ToList();
        _storage.Clear();
        _logger.LogInformation("Cleared all {Count} entries from shared context", keys.Count);

        // Notify all subscribers
        foreach (var key in keys)
        {
            NotifySubscribers(key, null);
        }
    }

    public IReadOnlyCollection<string> GetAllKeys()
    {
        return _storage.Keys.ToList().AsReadOnly();
    }

    public void SetWithExpiration<T>(string key, T value, TimeSpan expiration)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or empty", nameof(key));

        var entry = new ContextEntry
        {
            Value = value,
            Type = typeof(T),
            Timestamp = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.Add(expiration)
        };

        _storage[key] = entry;

        _logger.LogDebug(
            "Set key {Key} with type {Type} and expiration {Expiration}",
            key, typeof(T).Name, expiration
        );

        NotifySubscribers(key, value);
    }

    public string SubscribeToKey(string key, Action<string, object?> onChange)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or empty", nameof(key));
        if (onChange == null)
            throw new ArgumentNullException(nameof(onChange));

        var subscription = new ContextSubscription
        {
            SubscriptionId = Guid.NewGuid().ToString(),
            Key = key,
            OnChange = onChange
        };

        lock (_subscriptionLock)
        {
            if (!_subscriptions.TryGetValue(key, out var subscriptions))
            {
                subscriptions = new List<ContextSubscription>();
                _subscriptions[key] = subscriptions;
            }

            subscriptions.Add(subscription);
        }

        _logger.LogDebug("New subscription {SubscriptionId} for key {Key}", subscription.SubscriptionId, key);

        return subscription.SubscriptionId;
    }

    public void Unsubscribe(string subscriptionId)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId))
            return;

        lock (_subscriptionLock)
        {
            foreach (var kvp in _subscriptions)
            {
                var removed = kvp.Value.RemoveAll(s => s.SubscriptionId == subscriptionId);
                if (removed > 0)
                {
                    _logger.LogDebug("Unsubscribed {SubscriptionId} from key {Key}", subscriptionId, kvp.Key);

                    // Clean up empty subscription lists
                    if (kvp.Value.Count == 0)
                    {
                        _subscriptions.TryRemove(kvp.Key, out _);
                    }
                    break;
                }
            }
        }
    }

    public ISharedContext CreateScope(string scopeId)
    {
        if (string.IsNullOrWhiteSpace(scopeId))
            throw new ArgumentException("Scope ID cannot be null or empty", nameof(scopeId));

        var scopedContext = new SharedContext(_logger);
        _scopes[scopeId] = scopedContext;

        _logger.LogInformation("Created scoped context {ScopeId}", scopeId);

        return scopedContext;
    }

    public ISharedContext? GetScope(string scopeId)
    {
        if (string.IsNullOrWhiteSpace(scopeId))
            return null;

        _scopes.TryGetValue(scopeId, out var scope);
        return scope;
    }

    public bool RemoveScope(string scopeId)
    {
        if (string.IsNullOrWhiteSpace(scopeId))
            return false;

        var removed = _scopes.TryRemove(scopeId, out var scope);
        if (removed && scope is SharedContext sharedContext)
        {
            sharedContext.Dispose();
            _logger.LogInformation("Removed scoped context {ScopeId}", scopeId);
        }

        return removed;
    }

    private void NotifySubscribers(string key, object? value)
    {
        if (!_subscriptions.TryGetValue(key, out var subscriptions))
            return;

        List<ContextSubscription> subscribersCopy;
        lock (_subscriptionLock)
        {
            subscribersCopy = subscriptions.ToList();
        }

        foreach (var subscription in subscribersCopy)
        {
            try
            {
                subscription.OnChange(key, value);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error notifying subscriber {SubscriptionId} for key {Key}",
                    subscription.SubscriptionId, key
                );
            }
        }
    }

    private void CleanupExpiredEntries(object? state)
    {
        try
        {
            var now = DateTime.UtcNow;
            var expiredKeys = _storage
                .Where(kvp => kvp.Value.ExpiresAt.HasValue && kvp.Value.ExpiresAt.Value < now)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                if (_storage.TryRemove(key, out _))
                {
                    _logger.LogDebug("Cleaned up expired key {Key}", key);
                    NotifySubscribers(key, null);
                }
            }

            if (expiredKeys.Count > 0)
            {
                _logger.LogDebug("Cleaned up {Count} expired entries", expiredKeys.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during cleanup of expired entries");
        }
    }

    public void Dispose()
    {
        _expirationTimer?.Dispose();
        Clear();

        // Dispose all scopes
        foreach (var scope in _scopes.Values)
        {
            if (scope is SharedContext sharedContext)
            {
                sharedContext.Dispose();
            }
        }
        _scopes.Clear();
    }

    private class ContextEntry
    {
        public object? Value { get; set; }
        public Type Type { get; set; } = typeof(object);
        public DateTime Timestamp { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    private class ContextSubscription
    {
        public string SubscriptionId { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public Action<string, object?> OnChange { get; set; } = null!;
    }
}
