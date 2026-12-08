using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Application;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchApplicationApi XAmzTarget { get; init; }
}
