using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAlarmMuteRule>))]
public sealed class XAmzTargetPutAlarmMuteRule : OpenStringEnum<XAmzTargetPutAlarmMuteRule>
{
    private XAmzTargetPutAlarmMuteRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAlarmMuteRule GraniteServiceVersion20100801PutAlarmMuteRule = new(
        "GraniteServiceVersion20100801.PutAlarmMuteRule");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutAlarmMuteRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutAlarmMuteRule => onGraniteServiceVersion20100801PutAlarmMuteRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutAlarmMuteRule, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutAlarmMuteRule) onGraniteServiceVersion20100801PutAlarmMuteRule();
        else otherwise(Value);
    }
}
