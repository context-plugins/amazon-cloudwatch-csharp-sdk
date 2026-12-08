using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetCanaryRuns operation.
/// </summary>
public sealed record GetCanaryRunsRequest
{
    /// <summary>
    /// The name of the canary that you want to see runs for.
    /// </summary>
    public required string Name { get; init; }

    public CanaryRunsRequest? Body { get; init; }
}
