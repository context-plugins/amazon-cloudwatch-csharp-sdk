using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record BatchDeleteByResourceArns
{
    /// <summary>
    /// List of resource ARNs to delete.
    /// </summary>
    [JsonPropertyName("ResourceArns")]
    public required IReadOnlyList<string> ResourceArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instrumentation type: BREAKPOINT or PROBE.
    /// </summary>
    [JsonPropertyName("InstrumentationType")]
    public required InstrumentationType InstrumentationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteByResourceArns? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArns.ValueEquals(other.ResourceArns)
            && InstrumentationType.ValueEquals(other.InstrumentationType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArns);
        hash.AddValue(InstrumentationType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
