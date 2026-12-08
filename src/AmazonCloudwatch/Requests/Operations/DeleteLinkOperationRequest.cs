using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLink operation.
/// </summary>
public sealed record DeleteLinkOperationRequest
{
    public DeleteLinkRequest? Body { get; init; }
}
