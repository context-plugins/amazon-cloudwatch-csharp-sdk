using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeProblemObservations operation.
/// </summary>
public sealed record DescribeProblemObservationsOperationRequest
{
    public required XAmzTargetDescribeProblemObservations XAmzTarget { get; init; }
}
