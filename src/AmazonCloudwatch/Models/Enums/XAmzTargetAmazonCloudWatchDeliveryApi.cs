using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDeliveryApi>))]
public sealed class XAmzTargetAmazonCloudWatchDeliveryApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDeliveryApi>
{
    private XAmzTargetAmazonCloudWatchDeliveryApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDeliveryApi Logs20140328CreateDelivery = new(
        "Logs_20140328.CreateDelivery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateDelivery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateDelivery => onLogs20140328CreateDelivery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateDelivery, Action<string> otherwise)
    {
        if (this == Logs20140328CreateDelivery) onLogs20140328CreateDelivery();
        else otherwise(Value);
    }
}
