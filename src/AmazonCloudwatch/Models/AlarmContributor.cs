using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AlarmContributor
{
    /// <summary>
    /// The unique identifier for this alarm contributor.
    /// </summary>
    [JsonPropertyName("ContributorId")]
    public required string ContributorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of attributes that describe the contributor, such as metric dimensions and other identifying characteristics.
    /// </summary>
    [JsonPropertyName("ContributorAttributes")]
    public required IReadOnlyDictionary<string, string> ContributorAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// An explanation for the contributor's current state, providing context about why it is in its current condition.
    /// </summary>
    [JsonPropertyName("StateReason")]
    public required string StateReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the contributor last transitioned to its current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionedTimestamp")]
    public DateTimeOffset? StateTransitionedTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AlarmContributor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContributorId.ValueEquals(other.ContributorId)
            && ContributorAttributes.ValueEquals(other.ContributorAttributes)
            && StateReason.ValueEquals(other.StateReason)
            && StateTransitionedTimestamp.ValueEquals(other.StateTransitionedTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContributorId);
        hash.AddValue(ContributorAttributes);
        hash.AddValue(StateReason);
        hash.AddValue(StateTransitionedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
