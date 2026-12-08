using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricFilter
{
    /// <summary>
    /// The name of the metric filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterName")]
    public string? FilterName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterPattern")]
    public string? FilterPattern { get; init; }

    /// <summary>
    /// The metric transformations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricTransformations")]
    public IReadOnlyList<MetricTransformation>? MetricTransformations { get; init; }

    /// <summary>
    /// The creation time of the metric filter, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public int? CreationTime { get; init; }

    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// This parameter is valid only for log groups that have an active log transformer. For more information about log transformers, see PutTransformer. If this value is true, the metric filter is applied on the transformed version of the log events instead of the original ingested log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyOnTransformedLogs")]
    public bool? ApplyOnTransformedLogs { get; init; }

    /// <summary>
    /// The filter expression that specifies which log events are processed by this metric filter based on system fields. Returns the fieldSelectionCriteria value if it was specified when the metric filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldSelectionCriteria")]
    public string? FieldSelectionCriteria { get; init; }

    /// <summary>
    /// The list of system fields that are emitted as additional dimensions in the generated metrics. Returns the emitSystemFieldDimensions value if it was specified when the metric filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emitSystemFieldDimensions")]
    public IReadOnlyList<string>? EmitSystemFieldDimensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterName.ValueEquals(other.FilterName)
            && FilterPattern.ValueEquals(other.FilterPattern)
            && MetricTransformations.ValueEquals(other.MetricTransformations)
            && CreationTime.ValueEquals(other.CreationTime)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && ApplyOnTransformedLogs.ValueEquals(other.ApplyOnTransformedLogs)
            && FieldSelectionCriteria.ValueEquals(other.FieldSelectionCriteria)
            && EmitSystemFieldDimensions.ValueEquals(other.EmitSystemFieldDimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterName);
        hash.AddValue(FilterPattern);
        hash.AddValue(MetricTransformations);
        hash.AddValue(CreationTime);
        hash.AddValue(LogGroupName);
        hash.AddValue(ApplyOnTransformedLogs);
        hash.AddValue(FieldSelectionCriteria);
        hash.AddValue(EmitSystemFieldDimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
