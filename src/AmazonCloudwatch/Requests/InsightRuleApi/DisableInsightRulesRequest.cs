using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.InsightRuleApi;

/// <summary>
/// The inputs of the DisableInsightRules operation.
/// </summary>
public sealed record DisableInsightRulesRequest
{
    public required XAmzTargetDisableInsightRules XAmzTarget { get; init; }
}
