using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchAlarmMuteRuleApi>))]
public sealed class XAmzTargetAmazonCloudWatchAlarmMuteRuleApi : OpenStringEnum<XAmzTargetAmazonCloudWatchAlarmMuteRuleApi>
{
    private XAmzTargetAmazonCloudWatchAlarmMuteRuleApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchAlarmMuteRuleApi GraniteServiceVersion20100801DeleteAlarmMuteRule = new(
        "GraniteServiceVersion20100801.DeleteAlarmMuteRule");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteAlarmMuteRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteAlarmMuteRule => onGraniteServiceVersion20100801DeleteAlarmMuteRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteAlarmMuteRule, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DeleteAlarmMuteRule) onGraniteServiceVersion20100801DeleteAlarmMuteRule();
        else otherwise(Value);
    }
}
