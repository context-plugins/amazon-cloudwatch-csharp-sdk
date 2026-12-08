using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DryRunResult
{
    /// <summary>
    /// The number of log groups in the scope of the policy that were analyzed. This value is the sum of increasedRetentionLogGroupCount, decreasedRetentionLogGroupCount, and unchangedRetentionLogGroupCount, and does not include log groups that could not be analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalMatchedLogGroups")]
    public int? TotalMatchedLogGroups { get; init; }

    /// <summary>
    /// The number of log groups whose effective retention period would become longer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("increasedRetentionLogGroupCount")]
    public int? IncreasedRetentionLogGroupCount { get; init; }

    /// <summary>
    /// The number of log groups whose effective retention period would become shorter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decreasedRetentionLogGroupCount")]
    public int? DecreasedRetentionLogGroupCount { get; init; }

    /// <summary>
    /// The number of log groups whose effective retention period would not change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unchangedRetentionLogGroupCount")]
    public int? UnchangedRetentionLogGroupCount { get; init; }

    /// <summary>
    /// The number of log groups in the scope of the policy that could not be analyzed. These log groups are not included in totalMatchedLogGroups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAnalysisCount")]
    public int? FailedAnalysisCount { get; init; }

    /// <summary>
    /// Up to 20 log groups in the scope of the policy, sorted by stored bytes in descending order. This list can include log groups whose effective retention period would not change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topLogGroupsImpacted")]
    public IReadOnlyList<LogGroupImpact>? TopLogGroupsImpacted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DryRunResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalMatchedLogGroups.ValueEquals(other.TotalMatchedLogGroups)
            && IncreasedRetentionLogGroupCount.ValueEquals(other.IncreasedRetentionLogGroupCount)
            && DecreasedRetentionLogGroupCount.ValueEquals(other.DecreasedRetentionLogGroupCount)
            && UnchangedRetentionLogGroupCount.ValueEquals(other.UnchangedRetentionLogGroupCount)
            && FailedAnalysisCount.ValueEquals(other.FailedAnalysisCount)
            && TopLogGroupsImpacted.ValueEquals(other.TopLogGroupsImpacted)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalMatchedLogGroups);
        hash.AddValue(IncreasedRetentionLogGroupCount);
        hash.AddValue(DecreasedRetentionLogGroupCount);
        hash.AddValue(UnchangedRetentionLogGroupCount);
        hash.AddValue(FailedAnalysisCount);
        hash.AddValue(TopLogGroupsImpacted);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
