using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BatchDeleteRumMetricDefinitionsResponse
{
    /// <summary>
    /// An array of error objects, if the operation caused any errors.
    /// </summary>
    [JsonPropertyName("Errors")]
    public required IReadOnlyList<BatchDeleteRumMetricDefinitionsError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the metric definitions that were deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDefinitionIds")]
    public IReadOnlyList<string>? MetricDefinitionIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteRumMetricDefinitionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && MetricDefinitionIds.ValueEquals(other.MetricDefinitionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(MetricDefinitionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
