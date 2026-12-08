using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListSinks operation.
/// </summary>
public sealed record ListSinksOperationRequest
{
    public ListSinksRequest? Body { get; init; }
}
