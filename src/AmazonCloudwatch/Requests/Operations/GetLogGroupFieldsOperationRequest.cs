using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLogGroupFields operation.
/// </summary>
public sealed record GetLogGroupFieldsOperationRequest
{
    public required XAmzTargetGetLogGroupFields XAmzTarget { get; init; }
}
