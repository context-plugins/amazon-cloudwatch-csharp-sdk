using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DestinationApi;

/// <summary>
/// The inputs of the PutDestination operation.
/// </summary>
public sealed record PutDestinationOperationRequest
{
    public required XAmzTargetPutDestination XAmzTarget { get; init; }
}
