using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SyslogConfigurationApi;

/// <summary>
/// The inputs of the DeleteSyslogConfiguration operation.
/// </summary>
public sealed record DeleteSyslogConfigurationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchSyslogConfigurationApi XAmzTarget { get; init; }
}
