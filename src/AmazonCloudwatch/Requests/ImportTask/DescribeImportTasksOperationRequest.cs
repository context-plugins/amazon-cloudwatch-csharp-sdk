using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ImportTask;

/// <summary>
/// The inputs of the DescribeImportTasks operation.
/// </summary>
public sealed record DescribeImportTasksOperationRequest
{
    public required XAmzTargetDescribeImportTasks XAmzTarget { get; init; }
}
