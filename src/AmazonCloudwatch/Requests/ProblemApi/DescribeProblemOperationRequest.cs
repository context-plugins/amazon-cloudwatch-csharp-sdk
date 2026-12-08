using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ProblemApi;

/// <summary>
/// The inputs of the DescribeProblem operation.
/// </summary>
public sealed record DescribeProblemOperationRequest
{
    public required XAmzTargetAmazonCloudWatchProblemApi XAmzTarget { get; init; }
}
