using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLogFields operation.
/// </summary>
public sealed record GetLogFieldsOperationRequest
{
    public required XAmzTargetGetLogFields XAmzTarget { get; init; }
}
