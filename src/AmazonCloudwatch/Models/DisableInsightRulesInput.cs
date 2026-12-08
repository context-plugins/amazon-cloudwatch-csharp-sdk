using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DisableInsightRulesInput
{
    /// <summary>
    /// An array of the rule names to disable. If you need to find out the names of your rules, use DescribeInsightRules.
    /// </summary>
    [JsonPropertyName("RuleNames")]
    public required IReadOnlyList<string> RuleNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisableInsightRulesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleNames.ValueEquals(other.RuleNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
