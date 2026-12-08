using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LookupTableApi;

/// <summary>
/// The inputs of the DeleteLookupTable operation.
/// </summary>
public sealed record DeleteLookupTableOperationRequest
{
    public required XAmzTargetDeleteLookupTable XAmzTarget { get; init; }
}
