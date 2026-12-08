using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeliveryDestinationPolicy>))]
public sealed class XAmzTargetGetDeliveryDestinationPolicy : OpenStringEnum<XAmzTargetGetDeliveryDestinationPolicy>
{
    private XAmzTargetGetDeliveryDestinationPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeliveryDestinationPolicy Logs20140328GetDeliveryDestinationPolicy = new(
        "Logs_20140328.GetDeliveryDestinationPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetDeliveryDestinationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetDeliveryDestinationPolicy => onLogs20140328GetDeliveryDestinationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetDeliveryDestinationPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328GetDeliveryDestinationPolicy) onLogs20140328GetDeliveryDestinationPolicy();
        else otherwise(Value);
    }
}
