using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListLinks operation.
/// </summary>
public sealed record ListLinksOperationRequest
{
    public ListLinksRequest? Body { get; init; }
}
