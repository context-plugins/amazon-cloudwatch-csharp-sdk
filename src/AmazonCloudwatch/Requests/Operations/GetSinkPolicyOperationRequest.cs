using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetSinkPolicy operation.
/// </summary>
public sealed record GetSinkPolicyOperationRequest
{
    public GetSinkPolicyRequest? Body { get; init; }
}
