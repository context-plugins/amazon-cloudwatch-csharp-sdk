using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.InsightRuleApi;

/// <summary>
/// The inputs of the PutInsightRule operation.
/// </summary>
public sealed record PutInsightRuleRequest
{
    public required XAmzTargetPutInsightRule XAmzTarget { get; init; }
}
