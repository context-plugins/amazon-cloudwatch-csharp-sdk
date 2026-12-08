using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Application;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationOperationRequest
{
    public required XAmzTargetDeleteApplication XAmzTarget { get; init; }
}
