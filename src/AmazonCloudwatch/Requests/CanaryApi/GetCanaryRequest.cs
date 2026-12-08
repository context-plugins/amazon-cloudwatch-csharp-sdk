namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the GetCanary operation.
/// </summary>
public sealed record GetCanaryRequest
{
    /// <summary>
    /// The name of the canary that you want details for.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The DryRunId associated with an existing canary’s dry run. You can use this DryRunId to retrieve information about the dry run.
    /// </summary>
    public string? DryRunId { get; init; }
}
