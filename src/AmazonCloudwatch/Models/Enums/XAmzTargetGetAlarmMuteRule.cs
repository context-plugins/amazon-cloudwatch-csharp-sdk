using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAlarmMuteRule>))]
public sealed class XAmzTargetGetAlarmMuteRule : OpenStringEnum<XAmzTargetGetAlarmMuteRule>
{
    private XAmzTargetGetAlarmMuteRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAlarmMuteRule GraniteServiceVersion20100801GetAlarmMuteRule = new(
        "GraniteServiceVersion20100801.GetAlarmMuteRule");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetAlarmMuteRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetAlarmMuteRule => onGraniteServiceVersion20100801GetAlarmMuteRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetAlarmMuteRule, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetAlarmMuteRule) onGraniteServiceVersion20100801GetAlarmMuteRule();
        else otherwise(Value);
    }
}
