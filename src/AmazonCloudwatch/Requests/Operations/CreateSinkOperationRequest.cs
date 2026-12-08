using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the CreateSink operation.
/// </summary>
public sealed record CreateSinkOperationRequest
{
    public CreateSinkRequest? Body { get; init; }
}
