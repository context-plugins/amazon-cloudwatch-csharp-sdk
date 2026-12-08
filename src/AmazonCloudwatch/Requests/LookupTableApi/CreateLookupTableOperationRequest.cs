using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LookupTableApi;

/// <summary>
/// The inputs of the CreateLookupTable operation.
/// </summary>
public sealed record CreateLookupTableOperationRequest
{
    public required XAmzTargetAmazonCloudWatchLookupTableApi XAmzTarget { get; init; }
}
