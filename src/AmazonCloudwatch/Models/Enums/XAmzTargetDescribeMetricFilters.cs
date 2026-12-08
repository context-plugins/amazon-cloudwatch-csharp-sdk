using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetricFilters>))]
public sealed class XAmzTargetDescribeMetricFilters : OpenStringEnum<XAmzTargetDescribeMetricFilters>
{
    private XAmzTargetDescribeMetricFilters(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetricFilters Logs20140328DescribeMetricFilters = new(
        "Logs_20140328.DescribeMetricFilters");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeMetricFilters, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeMetricFilters => onLogs20140328DescribeMetricFilters(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeMetricFilters, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeMetricFilters) onLogs20140328DescribeMetricFilters();
        else otherwise(Value);
    }
}
