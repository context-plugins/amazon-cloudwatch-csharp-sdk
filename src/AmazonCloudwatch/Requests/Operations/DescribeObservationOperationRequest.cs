using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeObservation operation.
/// </summary>
public sealed record DescribeObservationOperationRequest
{
    public required XAmzTargetDescribeObservation XAmzTarget { get; init; }
}
