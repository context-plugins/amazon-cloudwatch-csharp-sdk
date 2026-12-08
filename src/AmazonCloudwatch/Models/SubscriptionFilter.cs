using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record SubscriptionFilter
{
    /// <summary>
    /// The name of the subscription filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterName")]
    public string? FilterName { get; init; }

    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterPattern")]
    public string? FilterPattern { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationArn")]
    public string? DestinationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distribution")]
    public Distribution? Distribution { get; init; }

    /// <summary>
    /// This parameter is valid only for log groups that have an active log transformer. For more information about log transformers, see PutTransformer. If this value is true, the subscription filter is applied on the transformed version of the log events instead of the original ingested log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyOnTransformedLogs")]
    public bool? ApplyOnTransformedLogs { get; init; }

    /// <summary>
    /// The creation time of the subscription filter, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public int? CreationTime { get; init; }

    /// <summary>
    /// The filter expression that specifies which log events are processed by this subscription filter based on system fields. Returns the fieldSelectionCriteria value if it was specified when the subscription filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldSelectionCriteria")]
    public string? FieldSelectionCriteria { get; init; }

    /// <summary>
    /// The list of system fields that are included in the log events sent to the subscription destination. Returns the emitSystemFields value if it was specified when the subscription filter was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emitSystemFields")]
    public IReadOnlyList<string>? EmitSystemFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubscriptionFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterName.ValueEquals(other.FilterName)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && FilterPattern.ValueEquals(other.FilterPattern)
            && DestinationArn.ValueEquals(other.DestinationArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && Distribution.ValueEquals(other.Distribution)
            && ApplyOnTransformedLogs.ValueEquals(other.ApplyOnTransformedLogs)
            && CreationTime.ValueEquals(other.CreationTime)
            && FieldSelectionCriteria.ValueEquals(other.FieldSelectionCriteria)
            && EmitSystemFields.ValueEquals(other.EmitSystemFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterName);
        hash.AddValue(LogGroupName);
        hash.AddValue(FilterPattern);
        hash.AddValue(DestinationArn);
        hash.AddValue(RoleArn);
        hash.AddValue(Distribution);
        hash.AddValue(ApplyOnTransformedLogs);
        hash.AddValue(CreationTime);
        hash.AddValue(FieldSelectionCriteria);
        hash.AddValue(EmitSystemFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
