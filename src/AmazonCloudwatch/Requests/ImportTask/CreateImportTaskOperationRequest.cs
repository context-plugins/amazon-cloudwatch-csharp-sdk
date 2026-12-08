using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ImportTask;

/// <summary>
/// The inputs of the CreateImportTask operation.
/// </summary>
public sealed record CreateImportTaskOperationRequest
{
    public required XAmzTargetCreateImportTask XAmzTarget { get; init; }
}
