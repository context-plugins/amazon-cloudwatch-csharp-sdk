using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteSink operation.
/// </summary>
public sealed record DeleteSinkOperationRequest
{
    public DeleteSinkRequest? Body { get; init; }
}
