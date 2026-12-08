using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LookupTableApi;

/// <summary>
/// The inputs of the GetLookupTable operation.
/// </summary>
public sealed record GetLookupTableOperationRequest
{
    public required XAmzTargetGetLookupTable XAmzTarget { get; init; }
}
