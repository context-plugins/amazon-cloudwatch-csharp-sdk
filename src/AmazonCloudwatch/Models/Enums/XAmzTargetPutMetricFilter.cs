using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutMetricFilter>))]
public sealed class XAmzTargetPutMetricFilter : OpenStringEnum<XAmzTargetPutMetricFilter>
{
    private XAmzTargetPutMetricFilter(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutMetricFilter Logs20140328PutMetricFilter = new("Logs_20140328.PutMetricFilter");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutMetricFilter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutMetricFilter => onLogs20140328PutMetricFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutMetricFilter, Action<string> otherwise)
    {
        if (this == Logs20140328PutMetricFilter) onLogs20140328PutMetricFilter();
        else otherwise(Value);
    }
}
