using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Application;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationOperationRequest
{
    public required XAmzTargetUpdateApplication XAmzTarget { get; init; }
}
