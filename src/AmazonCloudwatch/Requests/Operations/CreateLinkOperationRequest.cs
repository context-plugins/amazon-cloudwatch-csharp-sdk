using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the CreateLink operation.
/// </summary>
public sealed record CreateLinkOperationRequest
{
    public CreateLinkRequest? Body { get; init; }
}
