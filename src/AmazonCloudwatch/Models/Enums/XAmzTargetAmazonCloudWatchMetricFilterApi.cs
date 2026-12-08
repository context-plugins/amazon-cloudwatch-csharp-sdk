using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchMetricFilterApi>))]
public sealed class XAmzTargetAmazonCloudWatchMetricFilterApi : OpenStringEnum<XAmzTargetAmazonCloudWatchMetricFilterApi>
{
    private XAmzTargetAmazonCloudWatchMetricFilterApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchMetricFilterApi Logs20140328DeleteMetricFilter = new(
        "Logs_20140328.DeleteMetricFilter");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteMetricFilter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteMetricFilter => onLogs20140328DeleteMetricFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteMetricFilter, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteMetricFilter) onLogs20140328DeleteMetricFilter();
        else otherwise(Value);
    }
}
