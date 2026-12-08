using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StartLiveTail operation.
/// </summary>
public sealed record StartLiveTailOperationRequest
{
    public required XAmzTargetStartLiveTail XAmzTarget { get; init; }
}
