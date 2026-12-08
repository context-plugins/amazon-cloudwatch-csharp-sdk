using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LookupTableApi;

/// <summary>
/// The inputs of the UpdateLookupTable operation.
/// </summary>
public sealed record UpdateLookupTableOperationRequest
{
    public required XAmzTargetUpdateLookupTable XAmzTarget { get; init; }
}
