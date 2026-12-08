using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLink operation.
/// </summary>
public sealed record UpdateLinkOperationRequest
{
    public UpdateLinkRequest? Body { get; init; }
}
