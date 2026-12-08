using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Slo;

/// <summary>
/// The inputs of the CreateServiceLevelObjective operation.
/// </summary>
public sealed record CreateServiceLevelObjectiveRequest
{
    public SloRequest? Body { get; init; }
}
