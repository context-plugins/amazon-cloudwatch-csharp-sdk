using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLogRecord operation.
/// </summary>
public sealed record GetLogRecordOperationRequest
{
    public required XAmzTargetGetLogRecord XAmzTarget { get; init; }
}
