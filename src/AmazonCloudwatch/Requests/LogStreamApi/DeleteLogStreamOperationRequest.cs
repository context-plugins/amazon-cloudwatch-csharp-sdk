using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogStreamApi;

/// <summary>
/// The inputs of the DeleteLogStream operation.
/// </summary>
public sealed record DeleteLogStreamOperationRequest
{
    public required XAmzTargetDeleteLogStream XAmzTarget { get; init; }
}
