using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchAlarmsApi>))]
public sealed class XAmzTargetAmazonCloudWatchAlarmsApi : OpenStringEnum<XAmzTargetAmazonCloudWatchAlarmsApi>
{
    private XAmzTargetAmazonCloudWatchAlarmsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchAlarmsApi GraniteServiceVersion20100801DeleteAlarms = new(
        "GraniteServiceVersion20100801.DeleteAlarms");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteAlarms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801DeleteAlarms => onGraniteServiceVersion20100801DeleteAlarms(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteAlarms, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801DeleteAlarms) onGraniteServiceVersion20100801DeleteAlarms();
        else otherwise(Value);
    }
}
