using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Application;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsOperationRequest
{
    public required XAmzTargetListApplications XAmzTarget { get; init; }
}
