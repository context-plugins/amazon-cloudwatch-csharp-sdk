using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutBearerTokenAuthentication operation.
/// </summary>
public sealed record PutBearerTokenAuthenticationOperationRequest
{
    public required XAmzTargetPutBearerTokenAuthentication XAmzTarget { get; init; }
}
