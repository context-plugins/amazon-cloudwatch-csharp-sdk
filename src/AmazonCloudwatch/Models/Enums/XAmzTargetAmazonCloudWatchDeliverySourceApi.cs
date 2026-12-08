using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDeliverySourceApi>))]
public sealed class XAmzTargetAmazonCloudWatchDeliverySourceApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDeliverySourceApi>
{
    private XAmzTargetAmazonCloudWatchDeliverySourceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDeliverySourceApi Logs20140328DeleteDeliverySource = new(
        "Logs_20140328.DeleteDeliverySource");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDeliverySource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteDeliverySource => onLogs20140328DeleteDeliverySource(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDeliverySource, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDeliverySource) onLogs20140328DeleteDeliverySource();
        else otherwise(Value);
    }
}
