using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutSubscriptionFilter>))]
public sealed class XAmzTargetPutSubscriptionFilter : OpenStringEnum<XAmzTargetPutSubscriptionFilter>
{
    private XAmzTargetPutSubscriptionFilter(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutSubscriptionFilter Logs20140328PutSubscriptionFilter = new(
        "Logs_20140328.PutSubscriptionFilter");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutSubscriptionFilter, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutSubscriptionFilter => onLogs20140328PutSubscriptionFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutSubscriptionFilter, Action<string> otherwise)
    {
        if (this == Logs20140328PutSubscriptionFilter) onLogs20140328PutSubscriptionFilter();
        else otherwise(Value);
    }
}
