using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.InsightRuleApi;

/// <summary>
/// The inputs of the DescribeInsightRules operation.
/// </summary>
public sealed record DescribeInsightRulesRequest
{
    public required XAmzTargetDescribeInsightRules XAmzTarget { get; init; }
}
