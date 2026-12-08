using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record TestTransformerRequest
{
    /// <summary>
    /// This structure contains the configuration of this log transformer that you want to test. A log transformer is an array of processors, where each processor applies one type of transformation to the log events that are ingested.
    /// </summary>
    [JsonPropertyName("transformerConfig")]
    public required IReadOnlyList<Processor> TransformerConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of the raw log events that you want to use to test this transformer.
    /// </summary>
    [JsonPropertyName("logEventMessages")]
    public required IReadOnlyList<string> LogEventMessages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestTransformerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransformerConfig.ValueEquals(other.TransformerConfig)
            && LogEventMessages.ValueEquals(other.LogEventMessages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransformerConfig);
        hash.AddValue(LogEventMessages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
