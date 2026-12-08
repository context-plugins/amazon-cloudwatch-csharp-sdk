using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.InsightRuleApi;

/// <summary>
/// The inputs of the DeleteInsightRules operation.
/// </summary>
public sealed record DeleteInsightRulesRequest
{
    public required XAmzTargetAmazonCloudWatchInsightRuleApi XAmzTarget { get; init; }
}
