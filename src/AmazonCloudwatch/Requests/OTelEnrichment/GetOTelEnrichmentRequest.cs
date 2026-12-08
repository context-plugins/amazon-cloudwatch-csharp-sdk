using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.OTelEnrichment;

/// <summary>
/// The inputs of the GetOTelEnrichment operation.
/// </summary>
public sealed record GetOTelEnrichmentRequest
{
    public required XAmzTargetAmazonCloudWatchOTelEnrichmentApi XAmzTarget { get; init; }
}
