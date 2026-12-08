using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetSink operation.
/// </summary>
public sealed record GetSinkOperationRequest
{
    public GetSinkRequest? Body { get; init; }
}
