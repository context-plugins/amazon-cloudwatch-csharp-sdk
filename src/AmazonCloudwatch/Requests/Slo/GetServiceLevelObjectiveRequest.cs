namespace AmazonCloudwatch.Requests.Slo;

/// <summary>
/// The inputs of the GetServiceLevelObjective operation.
/// </summary>
public sealed record GetServiceLevelObjectiveRequest
{
    /// <summary>
    /// The ARN or name of the SLO that you want to retrieve information about. You can find the ARNs of SLOs by using the ListServiceLevelObjectives operation.
    /// </summary>
    public required string Id { get; init; }
}
