using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDeliveries>))]
public sealed class XAmzTargetDescribeDeliveries : OpenStringEnum<XAmzTargetDescribeDeliveries>
{
    private XAmzTargetDescribeDeliveries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDeliveries Logs20140328DescribeDeliveries = new(
        "Logs_20140328.DescribeDeliveries");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeDeliveries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeDeliveries => onLogs20140328DescribeDeliveries(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeDeliveries, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeDeliveries) onLogs20140328DescribeDeliveries();
        else otherwise(Value);
    }
}
