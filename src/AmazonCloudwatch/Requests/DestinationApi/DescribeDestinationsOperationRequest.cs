using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DestinationApi;

/// <summary>
/// The inputs of the DescribeDestinations operation.
/// </summary>
public sealed record DescribeDestinationsOperationRequest
{
    public required XAmzTargetDescribeDestinations XAmzTarget { get; init; }
}
