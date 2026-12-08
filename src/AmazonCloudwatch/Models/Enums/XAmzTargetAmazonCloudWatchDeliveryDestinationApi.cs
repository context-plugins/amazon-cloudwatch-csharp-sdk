using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDeliveryDestinationApi>))]
public sealed class XAmzTargetAmazonCloudWatchDeliveryDestinationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDeliveryDestinationApi>
{
    private XAmzTargetAmazonCloudWatchDeliveryDestinationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDeliveryDestinationApi Logs20140328DeleteDeliveryDestination = new(
        "Logs_20140328.DeleteDeliveryDestination");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDeliveryDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteDeliveryDestination => onLogs20140328DeleteDeliveryDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDeliveryDestination, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDeliveryDestination) onLogs20140328DeleteDeliveryDestination();
        else otherwise(Value);
    }
}
