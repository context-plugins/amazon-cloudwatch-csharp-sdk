using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutCompositeAlarm>))]
public sealed class XAmzTargetPutCompositeAlarm : OpenStringEnum<XAmzTargetPutCompositeAlarm>
{
    private XAmzTargetPutCompositeAlarm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutCompositeAlarm GraniteServiceVersion20100801PutCompositeAlarm = new(
        "GraniteServiceVersion20100801.PutCompositeAlarm");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutCompositeAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutCompositeAlarm => onGraniteServiceVersion20100801PutCompositeAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutCompositeAlarm, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutCompositeAlarm) onGraniteServiceVersion20100801PutCompositeAlarm();
        else otherwise(Value);
    }
}
