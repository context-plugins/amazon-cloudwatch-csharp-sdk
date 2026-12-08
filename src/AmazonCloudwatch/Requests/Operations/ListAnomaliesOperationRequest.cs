using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListAnomalies operation.
/// </summary>
public sealed record ListAnomaliesOperationRequest
{
    public required XAmzTargetListAnomalies XAmzTarget { get; init; }
}
