using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeImportTaskBatches operation.
/// </summary>
public sealed record DescribeImportTaskBatchesOperationRequest
{
    public required XAmzTargetDescribeImportTaskBatches XAmzTarget { get; init; }
}
