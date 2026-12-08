using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogStreamApi;

/// <summary>
/// The inputs of the DescribeLogStreams operation.
/// </summary>
public sealed record DescribeLogStreamsOperationRequest
{
    public required XAmzTargetDescribeLogStreams XAmzTarget { get; init; }
}
