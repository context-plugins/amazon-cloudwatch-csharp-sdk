using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the DescribeCanaries operation.
/// </summary>
public sealed record DescribeCanariesRequest
{
    public CanariesRequest? Body { get; init; }
}
