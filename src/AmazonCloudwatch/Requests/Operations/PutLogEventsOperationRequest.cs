using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutLogEvents operation.
/// </summary>
public sealed record PutLogEventsOperationRequest
{
    public required XAmzTargetPutLogEvents XAmzTarget { get; init; }
}
