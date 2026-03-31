namespace ResearchAutomation.Agents.Core.Memory;

/// <summary>
/// Interface for shared context that allows agents to share data and state
/// </summary>
public interface ISharedContext
{
    /// <summary>
    /// Store a value in the shared context
    /// </summary>
    void Set<T>(string key, T value);

    /// <summary>
    /// Get a value from the shared context
    /// </summary>
    T? Get<T>(string key);

    /// <summary>
    /// Try to get a value from the shared context
    /// </summary>
    bool TryGet<T>(string key, out T? value);

    /// <summary>
    /// Check if a key exists in the shared context
    /// </summary>
    bool ContainsKey(string key);

    /// <summary>
    /// Remove a key from the shared context
    /// </summary>
    bool Remove(string key);

    /// <summary>
    /// Clear all data from the shared context
    /// </summary>
    void Clear();

    /// <summary>
    /// Get all keys in the shared context
    /// </summary>
    IReadOnlyCollection<string> GetAllKeys();

    /// <summary>
    /// Store a value with expiration
    /// </summary>
    void SetWithExpiration<T>(string key, T value, TimeSpan expiration);

    /// <summary>
    /// Subscribe to changes on a specific key
    /// </summary>
    string SubscribeToKey(string key, Action<string, object?> onChange);

    /// <summary>
    /// Unsubscribe from key changes
    /// </summary>
    void Unsubscribe(string subscriptionId);

    /// <summary>
    /// Create a scoped context for a workflow
    /// </summary>
    ISharedContext CreateScope(string scopeId);

    /// <summary>
    /// Get a scoped context
    /// </summary>
    ISharedContext? GetScope(string scopeId);

    /// <summary>
    /// Remove a scoped context
    /// </summary>
    bool RemoveScope(string scopeId);
}
