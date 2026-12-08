using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Component;

/// <summary>
/// The inputs of the ListComponents operation.
/// </summary>
public sealed record ListComponentsOperationRequest
{
    public required XAmzTargetListComponents XAmzTarget { get; init; }
}
