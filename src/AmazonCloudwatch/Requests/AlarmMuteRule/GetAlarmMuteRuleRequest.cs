using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AlarmMuteRule;

/// <summary>
/// The inputs of the GetAlarmMuteRule operation.
/// </summary>
public sealed record GetAlarmMuteRuleRequest
{
    public required XAmzTargetGetAlarmMuteRule XAmzTarget { get; init; }
}
