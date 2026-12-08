using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ImportTask;

/// <summary>
/// The inputs of the CancelImportTask operation.
/// </summary>
public sealed record CancelImportTaskOperationRequest
{
    public required XAmzTargetAmazonCloudWatchImportTaskApi XAmzTarget { get; init; }
}
