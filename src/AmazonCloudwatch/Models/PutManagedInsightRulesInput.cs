using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutManagedInsightRulesInput
{
    /// <summary>
    /// A list of ManagedRules to enable.
    /// </summary>
    [JsonPropertyName("ManagedRules")]
    public required IReadOnlyList<ManagedRule> ManagedRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutManagedInsightRulesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ManagedRules.ValueEquals(other.ManagedRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ManagedRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
