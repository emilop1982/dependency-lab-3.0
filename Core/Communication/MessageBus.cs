using System.Collections.Concurrent;

namespace ResearchAutomation.Agents.Core.Communication;

/// <summary>
/// In-memory implementation of the message bus for inter-agent communication
/// </summary>
public class MessageBus : IMessageBus
{
    private readonly ILogger<MessageBus> _logger;
    private readonly ConcurrentDictionary<string, List<Subscription>> _subscriptions;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<AgentMessage>> _pendingRequests;
    private readonly object _subscriptionLock = new object();

    public MessageBus(ILogger<MessageBus> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _subscriptions = new ConcurrentDictionary<string, List<Subscription>>();
        _pendingRequests = new ConcurrentDictionary<string, TaskCompletionSource<AgentMessage>>();
    }

    public async Task PublishAsync(AgentMessage message, CancellationToken cancellationToken = default)
    {
        if (message == null)
            throw new ArgumentNullException(nameof(message));

        _logger.LogDebug(
            "Publishing message {MessageId} to topic {Topic} from {SenderId}",
            message.MessageId, message.Topic, message.SenderId
        );

        // Get subscriptions for this topic
        if (!_subscriptions.TryGetValue(message.Topic, out var subscriptions))
        {
            _logger.LogDebug("No subscribers for topic {Topic}", message.Topic);
            return;
        }

        // Create a copy to avoid modification during iteration
        List<Subscription> subscribersCopy;
        lock (_subscriptionLock)
        {
            subscribersCopy = subscriptions.ToList();
        }

        // Notify all subscribers
        var tasks = new List<Task>();
        foreach (var subscription in subscribersCopy)
        {
            // Apply filter if present
            if (subscription.Filter != null && !subscription.Filter(message))
            {
                continue;
            }

            // Skip if message has a specific recipient and this isn't it
            if (!string.IsNullOrEmpty(message.RecipientId) &&
                subscription.SubscriberId != message.RecipientId)
            {
                continue;
            }

            tasks.Add(InvokeHandlerAsync(subscription, message, cancellationToken));
        }

        await Task.WhenAll(tasks);

        _logger.LogDebug(
            "Message {MessageId} delivered to {Count} subscribers",
            message.MessageId, tasks.Count
        );
    }

    public string Subscribe(string topic, Func<AgentMessage, Task> handler)
    {
        return Subscribe(topic, handler, filter: null);
    }

    public string Subscribe(string topic, Func<AgentMessage, Task> handler, Func<AgentMessage, bool>? filter)
    {
        if (string.IsNullOrWhiteSpace(topic))
            throw new ArgumentException("Topic cannot be null or empty", nameof(topic));
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        var subscription = new Subscription
        {
            SubscriptionId = Guid.NewGuid().ToString(),
            Topic = topic,
            Handler = handler,
            Filter = filter,
            SubscriberId = string.Empty // Will be set by the agent
        };

        lock (_subscriptionLock)
        {
            if (!_subscriptions.TryGetValue(topic, out var subscriptions))
            {
                subscriptions = new List<Subscription>();
                _subscriptions[topic] = subscriptions;
            }

            subscriptions.Add(subscription);
        }

        _logger.LogInformation(
            "New subscription {SubscriptionId} registered for topic {Topic}",
            subscription.SubscriptionId, topic
        );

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
                    _logger.LogInformation(
                        "Subscription {SubscriptionId} removed from topic {Topic}",
                        subscriptionId, kvp.Key
                    );

                    // Clean up empty topic lists
                    if (kvp.Value.Count == 0)
                    {
                        _subscriptions.TryRemove(kvp.Key, out _);
                    }
                    break;
                }
            }
        }
    }

    public async Task SendDirectAsync(string recipientId, AgentMessage message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recipientId))
            throw new ArgumentException("Recipient ID cannot be null or empty", nameof(recipientId));
        if (message == null)
            throw new ArgumentNullException(nameof(message));

        message.RecipientId = recipientId;

        _logger.LogDebug(
            "Sending direct message {MessageId} from {SenderId} to {RecipientId}",
            message.MessageId, message.SenderId, recipientId
        );

        await PublishAsync(message, cancellationToken);
    }

    public async Task<AgentMessage?> RequestAsync(
        string recipientId,
        AgentMessage request,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recipientId))
            throw new ArgumentException("Recipient ID cannot be null or empty", nameof(recipientId));
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var correlationId = request.CorrelationId ?? Guid.NewGuid().ToString();
        request.CorrelationId = correlationId;

        var tcs = new TaskCompletionSource<AgentMessage>();
        _pendingRequests[correlationId] = tcs;

        try
        {
            // Send the request
            await SendDirectAsync(recipientId, request, cancellationToken);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token
            );

            linkedCts.Token.Register(() => tcs.TrySetCanceled());

            var response = await tcs.Task;
            return response;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning(
                "Request {CorrelationId} to {RecipientId} timed out or was cancelled",
                correlationId, recipientId
            );
            return null;
        }
        finally
        {
            _pendingRequests.TryRemove(correlationId, out _);
        }
    }

    public int GetSubscriberCount(string topic)
    {
        if (_subscriptions.TryGetValue(topic, out var subscriptions))
        {
            lock (_subscriptionLock)
            {
                return subscriptions.Count;
            }
        }
        return 0;
    }

    public void ClearAllSubscriptions()
    {
        lock (_subscriptionLock)
        {
            _subscriptions.Clear();
        }
        _logger.LogWarning("All subscriptions cleared");
    }

    private async Task InvokeHandlerAsync(Subscription subscription, AgentMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await subscription.Handler(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error invoking handler for subscription {SubscriptionId} on topic {Topic}",
                subscription.SubscriptionId, subscription.Topic
            );
        }
    }

    /// <summary>
    /// Internal method to complete pending requests (used when responses arrive)
    /// </summary>
    public void CompleteRequest(string correlationId, AgentMessage response)
    {
        if (_pendingRequests.TryRemove(correlationId, out var tcs))
        {
            tcs.TrySetResult(response);
        }
    }

    private class Subscription
    {
        public string SubscriptionId { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string SubscriberId { get; set; } = string.Empty;
        public Func<AgentMessage, Task> Handler { get; set; } = null!;
        public Func<AgentMessage, bool>? Filter { get; set; }
    }
}
