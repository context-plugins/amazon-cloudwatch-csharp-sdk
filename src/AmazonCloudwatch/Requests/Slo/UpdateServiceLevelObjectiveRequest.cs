using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Slo;

/// <summary>
/// The inputs of the UpdateServiceLevelObjective operation.
/// </summary>
public sealed record UpdateServiceLevelObjectiveRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or name of the service level objective that you want to update.
    /// </summary>
    public required string Id { get; init; }

    public SloRequestUpdateServiceLevelObjective? Body { get; init; }
}
