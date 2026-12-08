using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAlarmsForMetric>))]
public sealed class XAmzTargetDescribeAlarmsForMetric : OpenStringEnum<XAmzTargetDescribeAlarmsForMetric>
{
    private XAmzTargetDescribeAlarmsForMetric(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAlarmsForMetric GraniteServiceVersion20100801DescribeAlarmsForMetric = new(
        "GraniteServiceVersion20100801.DescribeAlarmsForMetric");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeAlarmsForMetric,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeAlarmsForMetric => onGraniteServiceVersion20100801DescribeAlarmsForMetric(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeAlarmsForMetric, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DescribeAlarmsForMetric) onGraniteServiceVersion20100801DescribeAlarmsForMetric();
        else otherwise(Value);
    }
}
