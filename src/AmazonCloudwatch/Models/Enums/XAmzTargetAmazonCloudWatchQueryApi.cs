using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchQueryApi>))]
public sealed class XAmzTargetAmazonCloudWatchQueryApi : OpenStringEnum<XAmzTargetAmazonCloudWatchQueryApi>
{
    private XAmzTargetAmazonCloudWatchQueryApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchQueryApi Logs20140328DescribeQueries = new(
        "Logs_20140328.DescribeQueries");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeQueries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeQueries => onLogs20140328DescribeQueries(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeQueries, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeQueries) onLogs20140328DescribeQueries();
        else otherwise(Value);
    }
}
