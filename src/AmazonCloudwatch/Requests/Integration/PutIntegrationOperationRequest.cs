using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Integration;

/// <summary>
/// The inputs of the PutIntegration operation.
/// </summary>
public sealed record PutIntegrationOperationRequest
{
    public required XAmzTargetPutIntegration XAmzTarget { get; init; }
}
