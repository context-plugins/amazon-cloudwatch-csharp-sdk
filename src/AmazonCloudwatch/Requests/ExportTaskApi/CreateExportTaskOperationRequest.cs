using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ExportTaskApi;

/// <summary>
/// The inputs of the CreateExportTask operation.
/// </summary>
public sealed record CreateExportTaskOperationRequest
{
    public required XAmzTargetCreateExportTask XAmzTarget { get; init; }
}
