using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the GetInsightRuleReport operation.
/// </summary>
public sealed record GetInsightRuleReportRequest
{
    public required XAmzTargetGetInsightRuleReport XAmzTarget { get; init; }
}
