using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Component;

/// <summary>
/// The inputs of the UpdateComponent operation.
/// </summary>
public sealed record UpdateComponentOperationRequest
{
    public required XAmzTargetUpdateComponent XAmzTarget { get; init; }
}
