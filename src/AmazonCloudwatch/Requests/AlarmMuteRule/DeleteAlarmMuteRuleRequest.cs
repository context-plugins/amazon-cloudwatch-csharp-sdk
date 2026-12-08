using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AlarmMuteRule;

/// <summary>
/// The inputs of the DeleteAlarmMuteRule operation.
/// </summary>
public sealed record DeleteAlarmMuteRuleRequest
{
    public required XAmzTargetAmazonCloudWatchAlarmMuteRuleApi XAmzTarget { get; init; }
}
