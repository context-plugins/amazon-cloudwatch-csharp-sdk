using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListServiceStates operation.
/// </summary>
public sealed record ListServiceStatesRequest
{
    public ServiceStatesRequest? Body { get; init; }
}
