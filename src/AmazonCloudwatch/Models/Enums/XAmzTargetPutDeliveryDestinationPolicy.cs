using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDeliveryDestinationPolicy>))]
public sealed class XAmzTargetPutDeliveryDestinationPolicy : OpenStringEnum<XAmzTargetPutDeliveryDestinationPolicy>
{
    private XAmzTargetPutDeliveryDestinationPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDeliveryDestinationPolicy Logs20140328PutDeliveryDestinationPolicy = new(
        "Logs_20140328.PutDeliveryDestinationPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDeliveryDestinationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDeliveryDestinationPolicy => onLogs20140328PutDeliveryDestinationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDeliveryDestinationPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutDeliveryDestinationPolicy) onLogs20140328PutDeliveryDestinationPolicy();
        else otherwise(Value);
    }
}
