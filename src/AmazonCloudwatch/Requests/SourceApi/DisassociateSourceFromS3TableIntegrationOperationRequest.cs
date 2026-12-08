using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SourceApi;

/// <summary>
/// The inputs of the DisassociateSourceFromS3TableIntegration operation.
/// </summary>
public sealed record DisassociateSourceFromS3TableIntegrationOperationRequest
{
    public required XAmzTargetDisassociateSourceFromS3TableIntegration XAmzTarget { get; init; }
}
