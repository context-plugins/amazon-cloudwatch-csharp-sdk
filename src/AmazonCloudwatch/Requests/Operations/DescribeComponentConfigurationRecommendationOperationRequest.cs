using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeComponentConfigurationRecommendation operation.
/// </summary>
public sealed record DescribeComponentConfigurationRecommendationOperationRequest
{
    public required XAmzTargetDescribeComponentConfigurationRecommendation XAmzTarget { get; init; }
}
