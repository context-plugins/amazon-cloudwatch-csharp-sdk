using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ServiceGroup
{
    /// <summary>
    /// The name of the grouping attribute, such as BusinessUnit or Environment.
    /// </summary>
    [JsonPropertyName("GroupName")]
    public required string GroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the grouping attribute for this service, such as Payments or Production.
    /// </summary>
    [JsonPropertyName("GroupValue")]
    public required string GroupValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source of the grouping attribute, such as TAG, OTEL, or DEFAULT.
    /// </summary>
    [JsonPropertyName("GroupSource")]
    public required string GroupSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for this grouping attribute value, used for filtering and API operations.
    /// </summary>
    [JsonPropertyName("GroupIdentifier")]
    public required string GroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
