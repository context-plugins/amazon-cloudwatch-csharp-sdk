using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Query;

/// <summary>
/// The inputs of the StartQuery2 operation.
/// </summary>
public sealed record StartQuery2Request
{
    public required XAmzTargetStartQuery XAmzTarget { get; init; }
}
