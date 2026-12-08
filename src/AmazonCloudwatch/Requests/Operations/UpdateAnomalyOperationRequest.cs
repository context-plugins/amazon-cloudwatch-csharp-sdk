using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAnomaly operation.
/// </summary>
public sealed record UpdateAnomalyOperationRequest
{
    public required XAmzTargetUpdateAnomaly XAmzTarget { get; init; }
}
