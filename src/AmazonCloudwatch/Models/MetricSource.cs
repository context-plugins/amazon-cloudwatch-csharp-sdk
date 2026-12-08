using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricSource
{
    /// <summary>
    /// Key attributes that identify the metric source.
    /// </summary>
    [JsonPropertyName("MetricSourceKeyAttributes")]
    public required IReadOnlyDictionary<string, string> MetricSourceKeyAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Additional attributes for the metric source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSourceAttributes")]
    public IReadOnlyDictionary<string, string>? MetricSourceAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricSourceKeyAttributes.ValueEquals(other.MetricSourceKeyAttributes)
            && MetricSourceAttributes.ValueEquals(other.MetricSourceAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricSourceKeyAttributes);
        hash.AddValue(MetricSourceAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
