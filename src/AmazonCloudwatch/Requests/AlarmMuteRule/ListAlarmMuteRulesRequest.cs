using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AlarmMuteRule;

/// <summary>
/// The inputs of the ListAlarmMuteRules operation.
/// </summary>
public sealed record ListAlarmMuteRulesRequest
{
    public required XAmzTargetListAlarmMuteRules XAmzTarget { get; init; }
}
