using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the BatchUpdateExclusionWindows operation.
/// </summary>
public sealed record BatchUpdateExclusionWindowsRequest
{
    public ExclusionWindowsRequest? Body { get; init; }
}
