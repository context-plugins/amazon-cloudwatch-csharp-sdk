using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ExportTaskApi;

/// <summary>
/// The inputs of the CancelExportTask operation.
/// </summary>
public sealed record CancelExportTaskOperationRequest
{
    public required XAmzTargetAmazonCloudWatchExportTaskApi XAmzTarget { get; init; }
}
