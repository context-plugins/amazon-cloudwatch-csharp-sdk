using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeConfigurationTemplates operation.
/// </summary>
public sealed record DescribeConfigurationTemplatesOperationRequest
{
    public required XAmzTargetDescribeConfigurationTemplates XAmzTarget { get; init; }
}
