namespace AmazonCloudwatch.Requests.PolicyApi;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyOperationRequest
{
    /// <summary>
    /// The app monitor that you want to remove the resource policy from.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Specifies a specific policy revision to delete. Provide a PolicyRevisionId to ensure an atomic delete operation. If the revision ID that you provide doesn't match the latest policy revision ID, the request will be rejected with an InvalidPolicyRevisionIdException error.
    /// </summary>
    public string? PolicyRevisionId { get; init; }
}
