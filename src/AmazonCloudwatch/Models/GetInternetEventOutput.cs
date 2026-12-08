using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetInternetEventOutput
{
    /// <summary>
    /// The internally-generated identifier of an internet event.
    /// </summary>
    [JsonPropertyName("EventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the internet event.
    /// </summary>
    [JsonPropertyName("EventArn")]
    public required string EventArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the internet event started.
    /// </summary>
    [JsonPropertyName("StartedAt")]
    public required string StartedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the internet event ended. If the event hasn't ended yet, this value is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndedAt")]
    public string? EndedAt { get; init; }

    [JsonPropertyName("ClientLocation")]
    public required ClientLocation ClientLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of network impairment.
    /// </summary>
    [JsonPropertyName("EventType")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the internet event.
    /// </summary>
    [JsonPropertyName("EventStatus")]
    public required string EventStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
