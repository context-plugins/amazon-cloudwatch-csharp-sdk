using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogPatternApi;

/// <summary>
/// The inputs of the DeleteLogPattern operation.
/// </summary>
public sealed record DeleteLogPatternOperationRequest
{
    public required XAmzTargetDeleteLogPattern XAmzTarget { get; init; }
}
