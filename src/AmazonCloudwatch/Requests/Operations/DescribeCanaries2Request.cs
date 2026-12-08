using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCanaries2 operation.
/// </summary>
public sealed record DescribeCanaries2Request
{
    public CanariesRequest? Body { get; init; }
}
