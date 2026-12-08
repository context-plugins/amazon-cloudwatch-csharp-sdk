using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetTransformerResponse
{
    /// <summary>
    /// The ARN of the log group that you specified in your request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupIdentifier")]
    public string? LogGroupIdentifier { get; init; }

    /// <summary>
    /// The creation time of the transformer, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public int? CreationTime { get; init; }

    /// <summary>
    /// The date and time when this transformer was most recently modified, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public int? LastModifiedTime { get; init; }

    /// <summary>
    /// This sructure contains the configuration of the requested transformer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transformerConfig")]
    public IReadOnlyList<Processor>? TransformerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTransformerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupIdentifier.ValueEquals(other.LogGroupIdentifier)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && TransformerConfig.ValueEquals(other.TransformerConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupIdentifier);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(TransformerConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
