using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Integration;

/// <summary>
/// The inputs of the DeleteIntegration operation.
/// </summary>
public sealed record DeleteIntegrationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchIntegrationApi XAmzTarget { get; init; }
}
