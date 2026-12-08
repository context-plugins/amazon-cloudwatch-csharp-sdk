namespace AmazonCloudwatch.Requests.Slo;

/// <summary>
/// The inputs of the DeleteServiceLevelObjective operation.
/// </summary>
public sealed record DeleteServiceLevelObjectiveRequest
{
    /// <summary>
    /// The ARN or name of the service level objective to delete.
    /// </summary>
    public required string Id { get; init; }
}
