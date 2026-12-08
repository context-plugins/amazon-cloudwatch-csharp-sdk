using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Component;

/// <summary>
/// The inputs of the DeleteComponent operation.
/// </summary>
public sealed record DeleteComponentOperationRequest
{
    public required XAmzTargetDeleteComponent XAmzTarget { get; init; }
}
