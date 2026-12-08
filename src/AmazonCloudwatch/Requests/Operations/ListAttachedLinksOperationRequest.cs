using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachedLinks operation.
/// </summary>
public sealed record ListAttachedLinksOperationRequest
{
    public ListAttachedLinksRequest? Body { get; init; }
}
