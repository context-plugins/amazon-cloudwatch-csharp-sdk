using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LookupTableApi;

/// <summary>
/// The inputs of the DescribeLookupTables operation.
/// </summary>
public sealed record DescribeLookupTablesOperationRequest
{
    public required XAmzTargetDescribeLookupTables XAmzTarget { get; init; }
}
