using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.InsightRuleApi;

/// <summary>
/// The inputs of the EnableInsightRules operation.
/// </summary>
public sealed record EnableInsightRulesRequest
{
    public required XAmzTargetEnableInsightRules XAmzTarget { get; init; }
}
