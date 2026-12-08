using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StartCanaryDryRun operation.
/// </summary>
public sealed record StartCanaryDryRunRequest
{
    /// <summary>
    /// The name of the canary that you want to dry run. To find canary names, use DescribeCanaries.
    /// </summary>
    public required string Name { get; init; }

    public CanaryDryRunStartRequest? Body { get; init; }
}
