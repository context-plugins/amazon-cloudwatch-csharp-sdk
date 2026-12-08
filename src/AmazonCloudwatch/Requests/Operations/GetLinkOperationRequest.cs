using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLink operation.
/// </summary>
public sealed record GetLinkOperationRequest
{
    public GetLinkRequest? Body { get; init; }
}
