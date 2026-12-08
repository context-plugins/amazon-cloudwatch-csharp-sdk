using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the GetDataset operation.
/// </summary>
public sealed record GetDatasetRequest
{
    public required XAmzTargetGetDataset XAmzTarget { get; init; }
}
