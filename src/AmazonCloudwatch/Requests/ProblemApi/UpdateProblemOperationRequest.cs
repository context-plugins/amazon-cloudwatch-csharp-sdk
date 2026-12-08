using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ProblemApi;

/// <summary>
/// The inputs of the UpdateProblem operation.
/// </summary>
public sealed record UpdateProblemOperationRequest
{
    public required XAmzTargetUpdateProblem XAmzTarget { get; init; }
}
