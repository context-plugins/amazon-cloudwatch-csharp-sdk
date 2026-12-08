using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.OTelEnrichment;

/// <summary>
/// The inputs of the StopOTelEnrichment operation.
/// </summary>
public sealed record StopOTelEnrichmentRequest
{
    public required XAmzTargetStopOTelEnrichment XAmzTarget { get; init; }
}
