using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAlarmHistory>))]
public sealed class XAmzTargetDescribeAlarmHistory : OpenStringEnum<XAmzTargetDescribeAlarmHistory>
{
    private XAmzTargetDescribeAlarmHistory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAlarmHistory GraniteServiceVersion20100801DescribeAlarmHistory = new(
        "GraniteServiceVersion20100801.DescribeAlarmHistory");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeAlarmHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeAlarmHistory => onGraniteServiceVersion20100801DescribeAlarmHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeAlarmHistory, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DescribeAlarmHistory) onGraniteServiceVersion20100801DescribeAlarmHistory();
        else otherwise(Value);
    }
}
