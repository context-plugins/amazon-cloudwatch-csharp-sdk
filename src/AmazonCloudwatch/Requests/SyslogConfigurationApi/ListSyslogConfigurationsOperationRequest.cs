using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SyslogConfigurationApi;

/// <summary>
/// The inputs of the ListSyslogConfigurations operation.
/// </summary>
public sealed record ListSyslogConfigurationsOperationRequest
{
    public required XAmzTargetListSyslogConfigurations XAmzTarget { get; init; }
}
