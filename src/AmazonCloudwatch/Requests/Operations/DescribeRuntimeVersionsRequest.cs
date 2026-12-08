using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeRuntimeVersions operation.
/// </summary>
public sealed record DescribeRuntimeVersionsRequest
{
    public RuntimeVersionsRequest? Body { get; init; }
}
