using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLogAlarm>))]
public sealed class XAmzTargetPutLogAlarm : OpenStringEnum<XAmzTargetPutLogAlarm>
{
    private XAmzTargetPutLogAlarm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLogAlarm GraniteServiceVersion20100801PutLogAlarm = new(
        "GraniteServiceVersion20100801.PutLogAlarm");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutLogAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801PutLogAlarm => onGraniteServiceVersion20100801PutLogAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutLogAlarm, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutLogAlarm) onGraniteServiceVersion20100801PutLogAlarm();
        else otherwise(Value);
    }
}
