using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record EvaluationWindow
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WallClockWindow")]
    public WallClockWindow? WallClockWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlidingWindow")]
    public IReadOnlyDictionary<string, JsonElement>? SlidingWindow
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationWindow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WallClockWindow.ValueEquals(other.WallClockWindow)
            && SlidingWindow.ValueEquals(other.SlidingWindow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WallClockWindow);
        hash.AddValue(SlidingWindow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
