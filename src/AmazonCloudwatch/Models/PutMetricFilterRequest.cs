using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutMetricFilterRequest
{
    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonPropertyName("logGroupName")]
    public required string LogGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the metric filter.
    /// </summary>
    [JsonPropertyName("filterName")]
    public required string FilterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A filter pattern for extracting metric data out of ingested log events.
    /// </summary>
    [JsonPropertyName("filterPattern")]
    public required string FilterPattern
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A collection of information that defines how metric data gets emitted.
    /// </summary>
    [JsonPropertyName("metricTransformations")]
    public required IReadOnlyList<MetricTransformation> MetricTransformations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter is valid only for log groups that have an active log transformer. For more information about log transformers, see PutTransformer. If the log group uses either a log-group level or account-level transformer, and you specify true, the metric filter will be applied on the transformed version of the log events instead of the original ingested log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyOnTransformedLogs")]
    public bool? ApplyOnTransformedLogs { get; init; }

    /// <summary>
    /// A filter expression that specifies which log events should be processed by this metric filter based on system fields such as source account and source region. Uses selection criteria syntax with operators like =, !=, AND, OR, IN, NOT IN. Example: @aws.region = "us-east-1" or @aws.account IN ["123456789012", "987654321098"]. Maximum length: 2000 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldSelectionCriteria")]
    public string? FieldSelectionCriteria { get; init; }

    /// <summary>
    /// A list of system fields to emit as additional dimensions in the generated metrics. Valid values are @aws.account and @aws.region. These dimensions help identify the source of centralized log data and count toward the total dimension limit for metric filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emitSystemFieldDimensions")]
    public IReadOnlyList<string>? EmitSystemFieldDimensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutMetricFilterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupName.ValueEquals(other.LogGroupName)
            && FilterName.ValueEquals(other.FilterName)
            && FilterPattern.ValueEquals(other.FilterPattern)
            && MetricTransformations.ValueEquals(other.MetricTransformations)
            && ApplyOnTransformedLogs.ValueEquals(other.ApplyOnTransformedLogs)
            && FieldSelectionCriteria.ValueEquals(other.FieldSelectionCriteria)
            && EmitSystemFieldDimensions.ValueEquals(other.EmitSystemFieldDimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupName);
        hash.AddValue(FilterName);
        hash.AddValue(FilterPattern);
        hash.AddValue(MetricTransformations);
        hash.AddValue(ApplyOnTransformedLogs);
        hash.AddValue(FieldSelectionCriteria);
        hash.AddValue(EmitSystemFieldDimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
