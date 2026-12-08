using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAlarms>))]
public sealed class XAmzTargetDescribeAlarms : OpenStringEnum<XAmzTargetDescribeAlarms>
{
    private XAmzTargetDescribeAlarms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAlarms GraniteServiceVersion20100801DescribeAlarms = new(
        "GraniteServiceVersion20100801.DescribeAlarms");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeAlarms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeAlarms => onGraniteServiceVersion20100801DescribeAlarms(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeAlarms, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801DescribeAlarms) onGraniteServiceVersion20100801DescribeAlarms();
        else otherwise(Value);
    }
}
