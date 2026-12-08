using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.OTelEnrichment;

/// <summary>
/// The inputs of the UpdateOTelEnrichment operation.
/// </summary>
public sealed record UpdateOTelEnrichmentRequest
{
    public required XAmzTargetUpdateOTelEnrichment XAmzTarget { get; init; }
}
