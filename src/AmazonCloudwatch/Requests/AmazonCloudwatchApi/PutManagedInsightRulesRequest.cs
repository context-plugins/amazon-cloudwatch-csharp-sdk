using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the PutManagedInsightRules operation.
/// </summary>
public sealed record PutManagedInsightRulesRequest
{
    public required XAmzTargetPutManagedInsightRules XAmzTarget { get; init; }
}
