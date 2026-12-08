using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the DescribeCanariesLastRun operation.
/// </summary>
public sealed record DescribeCanariesLastRunRequest
{
    public CanariesLastRunRequest? Body { get; init; }
}
