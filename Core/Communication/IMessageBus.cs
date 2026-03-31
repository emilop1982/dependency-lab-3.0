namespace ResearchAutomation.Agents.Core.Communication;

/// <summary>
/// Interface for the message bus that handles inter-agent communication
/// </summary>
public interface IMessageBus
{
    /// <summary>
    /// Publish a message to a topic
    /// </summary>
    Task PublishAsync(AgentMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Subscribe to a topic
    /// </summary>
    /// <param name="topic">Topic to subscribe to</param>
    /// <param name="handler">Handler for received messages</param>
    /// <returns>Subscription ID</returns>
    string Subscribe(string topic, Func<AgentMessage, Task> handler);

    /// <summary>
    /// Subscribe to a topic with a filter
    /// </summary>
    string Subscribe(string topic, Func<AgentMessage, Task> handler, Func<AgentMessage, bool> filter);

    /// <summary>
    /// Unsubscribe from a topic
    /// </summary>
    void Unsubscribe(string subscriptionId);

    /// <summary>
    /// Send a direct message to a specific agent
    /// </summary>
    Task SendDirectAsync(string recipientId, AgentMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Request-response pattern: send a request and wait for response
    /// </summary>
    Task<AgentMessage?> RequestAsync(
        string recipientId,
        AgentMessage request,
        TimeSpan timeout,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get all active subscriptions for a topic
    /// </summary>
    int GetSubscriberCount(string topic);

    /// <summary>
    /// Clear all subscriptions (use with caution)
    /// </summary>
    void ClearAllSubscriptions();
}
