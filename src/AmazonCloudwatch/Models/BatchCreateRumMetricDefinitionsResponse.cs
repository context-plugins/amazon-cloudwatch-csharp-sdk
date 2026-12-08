using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BatchCreateRumMetricDefinitionsResponse
{
    /// <summary>
    /// An array of error objects, if the operation caused any errors.
    /// </summary>
    [JsonPropertyName("Errors")]
    public required IReadOnlyList<BatchCreateRumMetricDefinitionsError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of structures that define the extended metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricDefinitions")]
    public IReadOnlyList<MetricDefinition>? MetricDefinitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchCreateRumMetricDefinitionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && MetricDefinitions.ValueEquals(other.MetricDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(MetricDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
