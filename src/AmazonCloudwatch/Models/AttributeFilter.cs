using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AttributeFilter
{
    /// <summary>
    /// The name of the attribute to filter by, such as Platform, Environment, or BusinessUnit.
    /// </summary>
    [JsonPropertyName("AttributeFilterName")]
    public required string AttributeFilterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of values to match for the specified attribute. Services that have any of these values for the attribute will be included in the results.
    /// </summary>
    [JsonPropertyName("AttributeFilterValues")]
    public required IReadOnlyList<string> AttributeFilterValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeFilterName.ValueEquals(other.AttributeFilterName)
            && AttributeFilterValues.ValueEquals(other.AttributeFilterValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeFilterName);
        hash.AddValue(AttributeFilterValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
