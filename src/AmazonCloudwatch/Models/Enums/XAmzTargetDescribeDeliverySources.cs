using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDeliverySources>))]
public sealed class XAmzTargetDescribeDeliverySources : OpenStringEnum<XAmzTargetDescribeDeliverySources>
{
    private XAmzTargetDescribeDeliverySources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDeliverySources Logs20140328DescribeDeliverySources = new(
        "Logs_20140328.DescribeDeliverySources");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeDeliverySources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeDeliverySources => onLogs20140328DescribeDeliverySources(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeDeliverySources, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeDeliverySources) onLogs20140328DescribeDeliverySources();
        else otherwise(Value);
    }
}
