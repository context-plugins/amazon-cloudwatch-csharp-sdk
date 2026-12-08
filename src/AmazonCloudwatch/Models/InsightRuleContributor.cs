using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record InsightRuleContributor
{
    /// <summary>
    /// One of the log entry field keywords that is used to define contributors for this rule.
    /// </summary>
    [JsonPropertyName("Keys")]
    public required IReadOnlyList<string> Keys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An approximation of the aggregate value that comes from this contributor.
    /// </summary>
    [JsonPropertyName("ApproximateAggregateValue")]
    public required double ApproximateAggregateValue { get; init; }

    /// <summary>
    /// An array of the data points where this contributor is present. Only the data points when this contributor appeared are included in the array.
    /// </summary>
    [JsonPropertyName("Datapoints")]
    public required IReadOnlyList<InsightRuleContributorDatapoint> Datapoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsightRuleContributor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Keys.ValueEquals(other.Keys)
            && ApproximateAggregateValue.ValueEquals(other.ApproximateAggregateValue)
            && Datapoints.ValueEquals(other.Datapoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Keys);
        hash.AddValue(ApproximateAggregateValue);
        hash.AddValue(Datapoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
