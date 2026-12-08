using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the ListManagedInsightRules operation.
/// </summary>
public sealed record ListManagedInsightRulesRequest
{
    public required XAmzTargetListManagedInsightRules XAmzTarget { get; init; }
}
