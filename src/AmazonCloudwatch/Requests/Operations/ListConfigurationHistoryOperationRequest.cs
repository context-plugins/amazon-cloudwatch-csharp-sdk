using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListConfigurationHistory operation.
/// </summary>
public sealed record ListConfigurationHistoryOperationRequest
{
    public required XAmzTargetListConfigurationHistory XAmzTarget { get; init; }
}
