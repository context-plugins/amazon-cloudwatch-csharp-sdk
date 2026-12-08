using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliverySourceApi;

/// <summary>
/// The inputs of the PutDeliverySource operation.
/// </summary>
public sealed record PutDeliverySourceOperationRequest
{
    public required XAmzTargetPutDeliverySource XAmzTarget { get; init; }
}
