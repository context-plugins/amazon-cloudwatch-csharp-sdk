using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutTransformerRequest
{
    /// <summary>
    /// Specify either the name or ARN of the log group to create the transformer for.
    /// </summary>
    [JsonPropertyName("logGroupIdentifier")]
    public required string LogGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This structure contains the configuration of this log transformer. A log transformer is an array of processors, where each processor applies one type of transformation to the log events that are ingested.
    /// </summary>
    [JsonPropertyName("transformerConfig")]
    public required IReadOnlyList<Processor> TransformerConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutTransformerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupIdentifier.ValueEquals(other.LogGroupIdentifier)
            && TransformerConfig.ValueEquals(other.TransformerConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupIdentifier);
        hash.AddValue(TransformerConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
