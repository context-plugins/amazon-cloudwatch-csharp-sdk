using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GroupingAttributeDefinition
{
    /// <summary>
    /// The friendly name for this grouping attribute, such as BusinessUnit or Environment. This name is used to identify the grouping in the console and APIs.
    /// </summary>
    [JsonPropertyName("GroupingName")]
    public required string GroupingName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of source keys used to derive the grouping attribute value from telemetry data, Amazon Web Services tags, or other sources. For example, ["business_unit", "team"] would look for values in those fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupingSourceKeys")]
    public IReadOnlyList<string>? GroupingSourceKeys { get; init; }

    /// <summary>
    /// The default value to use for this grouping attribute when no value can be derived from the source keys. This ensures all services have a grouping value even if the source data is missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultGroupingValue")]
    public string? DefaultGroupingValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GroupingAttributeDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupingName.ValueEquals(other.GroupingName)
            && GroupingSourceKeys.ValueEquals(other.GroupingSourceKeys)
            && DefaultGroupingValue.ValueEquals(other.DefaultGroupingValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupingName);
        hash.AddValue(GroupingSourceKeys);
        hash.AddValue(DefaultGroupingValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
