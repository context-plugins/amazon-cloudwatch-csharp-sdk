using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutMetricAlarm>))]
public sealed class XAmzTargetPutMetricAlarm : OpenStringEnum<XAmzTargetPutMetricAlarm>
{
    private XAmzTargetPutMetricAlarm(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutMetricAlarm GraniteServiceVersion20100801PutMetricAlarm = new(
        "GraniteServiceVersion20100801.PutMetricAlarm");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutMetricAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutMetricAlarm => onGraniteServiceVersion20100801PutMetricAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutMetricAlarm, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutMetricAlarm) onGraniteServiceVersion20100801PutMetricAlarm();
        else otherwise(Value);
    }
}
