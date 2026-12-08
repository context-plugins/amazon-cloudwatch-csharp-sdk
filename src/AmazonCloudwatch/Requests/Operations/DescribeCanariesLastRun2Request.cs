using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCanariesLastRun2 operation.
/// </summary>
public sealed record DescribeCanariesLastRun2Request
{
    public CanariesLastRunRequest? Body { get; init; }
}
