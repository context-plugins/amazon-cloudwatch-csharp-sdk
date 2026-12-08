using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchSubscriptionFilterApi>))]
public sealed class XAmzTargetAmazonCloudWatchSubscriptionFilterApi : OpenStringEnum<XAmzTargetAmazonCloudWatchSubscriptionFilterApi>
{
    private XAmzTargetAmazonCloudWatchSubscriptionFilterApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchSubscriptionFilterApi Logs20140328DeleteSubscriptionFilter = new(
        "Logs_20140328.DeleteSubscriptionFilter");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteSubscriptionFilter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteSubscriptionFilter => onLogs20140328DeleteSubscriptionFilter(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteSubscriptionFilter, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteSubscriptionFilter) onLogs20140328DeleteSubscriptionFilter();
        else otherwise(Value);
    }
}
