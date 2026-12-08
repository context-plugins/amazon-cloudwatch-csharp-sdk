using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.PolicyApi;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyOperationRequest
{
    /// <summary>
    /// The name of the app monitor that you want to apply this resource-based policy to. To find the names of your app monitors, you can use the ListAppMonitors operation.
    /// </summary>
    public required string Name { get; init; }

    public AppmonitorPolicyRequest? Body { get; init; }
}
