using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSubscriptionFilters>))]
public sealed class XAmzTargetDescribeSubscriptionFilters : OpenStringEnum<XAmzTargetDescribeSubscriptionFilters>
{
    private XAmzTargetDescribeSubscriptionFilters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSubscriptionFilters Logs20140328DescribeSubscriptionFilters = new(
        "Logs_20140328.DescribeSubscriptionFilters");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeSubscriptionFilters,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeSubscriptionFilters => onLogs20140328DescribeSubscriptionFilters(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeSubscriptionFilters, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeSubscriptionFilters) onLogs20140328DescribeSubscriptionFilters();
        else otherwise(Value);
    }
}
