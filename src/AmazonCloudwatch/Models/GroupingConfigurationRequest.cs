using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GroupingConfigurationRequest
{
    /// <summary>
    /// An array of grouping attribute definitions that specify how services should be grouped. Each definition includes a friendly name, source keys to derive the grouping value from, and an optional default value.
    /// </summary>
    [JsonPropertyName("GroupingAttributeDefinitions")]
    public required IReadOnlyList<GroupingAttributeDefinition> GroupingAttributeDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GroupingConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupingAttributeDefinitions.ValueEquals(other.GroupingAttributeDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupingAttributeDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
