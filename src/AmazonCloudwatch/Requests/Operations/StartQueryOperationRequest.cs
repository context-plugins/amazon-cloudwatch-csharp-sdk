using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StartQuery operation.
/// </summary>
public sealed record StartQueryOperationRequest
{
    public required XAmzTargetStartQuery XAmzTarget { get; init; }
}
