using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Component;

/// <summary>
/// The inputs of the CreateComponent operation.
/// </summary>
public sealed record CreateComponentOperationRequest
{
    public required XAmzTargetAmazonCloudWatchComponentApi XAmzTarget { get; init; }
}
