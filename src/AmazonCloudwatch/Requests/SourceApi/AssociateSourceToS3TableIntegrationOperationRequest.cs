using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SourceApi;

/// <summary>
/// The inputs of the AssociateSourceToS3TableIntegration operation.
/// </summary>
public sealed record AssociateSourceToS3TableIntegrationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchSourceApi XAmzTarget { get; init; }
}
