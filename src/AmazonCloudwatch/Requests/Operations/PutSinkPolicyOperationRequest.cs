using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutSinkPolicy operation.
/// </summary>
public sealed record PutSinkPolicyOperationRequest
{
    public PutSinkPolicyRequest? Body { get; init; }
}
