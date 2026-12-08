using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SourceApi;

/// <summary>
/// The inputs of the ListSourcesForS3TableIntegration operation.
/// </summary>
public sealed record ListSourcesForS3TableIntegrationOperationRequest
{
    public required XAmzTargetListSourcesForS3TableIntegration XAmzTarget { get; init; }
}
