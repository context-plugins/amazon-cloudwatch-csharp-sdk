using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ExportTaskApi;

/// <summary>
/// The inputs of the DescribeExportTasks operation.
/// </summary>
public sealed record DescribeExportTasksOperationRequest
{
    public required XAmzTargetDescribeExportTasks XAmzTarget { get; init; }
}
