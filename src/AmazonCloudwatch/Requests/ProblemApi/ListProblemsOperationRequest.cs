using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ProblemApi;

/// <summary>
/// The inputs of the ListProblems operation.
/// </summary>
public sealed record ListProblemsOperationRequest
{
    public required XAmzTargetListProblems XAmzTarget { get; init; }
}
