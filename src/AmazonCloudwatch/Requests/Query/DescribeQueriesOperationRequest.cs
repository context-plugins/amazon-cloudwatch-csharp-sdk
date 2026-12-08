using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Query;

/// <summary>
/// The inputs of the DescribeQueries operation.
/// </summary>
public sealed record DescribeQueriesOperationRequest
{
    public required XAmzTargetAmazonCloudWatchQueryApi XAmzTarget { get; init; }
}
