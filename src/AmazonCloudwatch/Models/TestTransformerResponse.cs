using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record TestTransformerResponse
{
    /// <summary>
    /// An array where each member of the array includes both the original version and the transformed version of one of the log events that you input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transformedLogs")]
    public IReadOnlyList<TransformedLogRecord>? TransformedLogs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestTransformerResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TransformedLogs.ValueEquals(other.TransformedLogs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TransformedLogs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
