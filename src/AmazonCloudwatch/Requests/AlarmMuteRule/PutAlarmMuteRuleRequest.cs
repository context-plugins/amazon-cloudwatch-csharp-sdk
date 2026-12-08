using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AlarmMuteRule;

/// <summary>
/// The inputs of the PutAlarmMuteRule operation.
/// </summary>
public sealed record PutAlarmMuteRuleRequest
{
    public required XAmzTargetPutAlarmMuteRule XAmzTarget { get; init; }
}
