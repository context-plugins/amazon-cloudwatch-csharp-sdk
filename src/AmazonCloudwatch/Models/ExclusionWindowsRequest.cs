using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ExclusionWindowsRequest
{
    /// <summary>
    /// The list of SLO IDs to add or remove exclusion windows from.
    /// </summary>
    [JsonPropertyName("SloIds")]
    public required IReadOnlyList<string> SloIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of exclusion windows to add to the specified SLOs. You can add up to 10 exclusion windows per SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddExclusionWindows")]
    public IReadOnlyList<ExclusionWindow>? AddExclusionWindows { get; init; }

    /// <summary>
    /// A list of exclusion windows to remove from the specified SLOs. The window configuration must match an existing exclusion window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveExclusionWindows")]
    public IReadOnlyList<ExclusionWindow>? RemoveExclusionWindows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExclusionWindowsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SloIds.ValueEquals(other.SloIds)
            && AddExclusionWindows.ValueEquals(other.AddExclusionWindows)
            && RemoveExclusionWindows.ValueEquals(other.RemoveExclusionWindows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SloIds);
        hash.AddValue(AddExclusionWindows);
        hash.AddValue(RemoveExclusionWindows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
