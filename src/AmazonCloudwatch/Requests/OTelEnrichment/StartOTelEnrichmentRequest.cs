using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.OTelEnrichment;

/// <summary>
/// The inputs of the StartOTelEnrichment operation.
/// </summary>
public sealed record StartOTelEnrichmentRequest
{
    public required XAmzTargetStartOTelEnrichment XAmzTarget { get; init; }
}
