namespace ResearchAutomation.Agents.Core.Communication;

/// <summary>
/// Types of messages that can be sent between agents
/// </summary>
public enum MessageType
{
    TaskAssignment,
    TaskResult,
    TaskCancellation,
    StatusUpdate,
    DataRequest,
    DataResponse,
    ErrorNotification,
    Warning,
    Information,
    WorkflowEvent,
    SystemEvent
}

/// <summary>
/// Represents a message sent between agents
/// </summary>
public class AgentMessage
{
    /// <summary>
    /// Unique identifier for this message
    /// </summary>
    public string MessageId { get; set; }

    /// <summary>
    /// Type of message
    /// </summary>
    public MessageType Type { get; set; }

    /// <summary>
    /// ID of the sender agent
    /// </summary>
    public string SenderId { get; set; }

    /// <summary>
    /// ID of the recipient agent (null for broadcast)
    /// </summary>
    public string? RecipientId { get; set; }

    /// <summary>
    /// Topic/channel for this message
    /// </summary>
    public string Topic { get; set; }

    /// <summary>
    /// Message payload
    /// </summary>
    public Dictionary<string, object> Payload { get; set; }

    /// <summary>
    /// When the message was created
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Correlation ID for tracking related messages
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Priority of the message
    /// </summary>
    public MessagePriority Priority { get; set; }

    /// <summary>
    /// Additional metadata
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; }

    public AgentMessage()
    {
        MessageId = Guid.NewGuid().ToString();
        SenderId = string.Empty;
        Topic = string.Empty;
        Payload = new Dictionary<string, object>();
        Metadata = new Dictionary<string, string>();
        Timestamp = DateTime.UtcNow;
        Priority = MessagePriority.Normal;
    }

    public AgentMessage(string senderId, string topic, MessageType type) : this()
    {
        SenderId = senderId;
        Topic = topic;
        Type = type;
    }

    /// <summary>
    /// Add data to the message payload
    /// </summary>
    public AgentMessage WithPayload(string key, object value)
    {
        Payload[key] = value;
        return this;
    }

    /// <summary>
    /// Set the recipient
    /// </summary>
    public AgentMessage To(string recipientId)
    {
        RecipientId = recipientId;
        return this;
    }

    /// <summary>
    /// Set correlation ID
    /// </summary>
    public AgentMessage WithCorrelation(string correlationId)
    {
        CorrelationId = correlationId;
        return this;
    }

    /// <summary>
    /// Set priority
    /// </summary>
    public AgentMessage WithPriority(MessagePriority priority)
    {
        Priority = priority;
        return this;
    }

    /// <summary>
    /// Add metadata
    /// </summary>
    public AgentMessage WithMetadata(string key, string value)
    {
        Metadata[key] = value;
        return this;
    }

    /// <summary>
    /// Get typed payload data
    /// </summary>
    public T? GetPayload<T>(string key)
    {
        if (Payload.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default;
    }
}

/// <summary>
/// Priority levels for messages
/// </summary>
public enum MessagePriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Critical = 3
}
