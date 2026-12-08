using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SyslogConfigurationApi;

/// <summary>
/// The inputs of the PutSyslogConfiguration operation.
/// </summary>
public sealed record PutSyslogConfigurationOperationRequest
{
    public required XAmzTargetPutSyslogConfiguration XAmzTarget { get; init; }
}
