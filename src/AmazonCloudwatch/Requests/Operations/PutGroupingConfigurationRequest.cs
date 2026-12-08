using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutGroupingConfiguration operation.
/// </summary>
public sealed record PutGroupingConfigurationRequest
{
    public GroupingConfigurationRequest? Body { get; init; }
}
