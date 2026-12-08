namespace AmazonCloudwatch.Requests.PolicyApi;

/// <summary>
/// The inputs of the GetResourcePolicy operation.
/// </summary>
public sealed record GetResourcePolicyRequest
{
    /// <summary>
    /// The name of the app monitor that is associated with the resource-based policy that you want to view.
    /// </summary>
    public required string Name { get; init; }
}
