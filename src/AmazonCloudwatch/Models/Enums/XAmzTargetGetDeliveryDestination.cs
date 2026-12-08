using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeliveryDestination>))]
public sealed class XAmzTargetGetDeliveryDestination : OpenStringEnum<XAmzTargetGetDeliveryDestination>
{
    private XAmzTargetGetDeliveryDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeliveryDestination Logs20140328GetDeliveryDestination = new(
        "Logs_20140328.GetDeliveryDestination");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetDeliveryDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetDeliveryDestination => onLogs20140328GetDeliveryDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetDeliveryDestination, Action<string> otherwise)
    {
        if (this == Logs20140328GetDeliveryDestination) onLogs20140328GetDeliveryDestination();
        else otherwise(Value);
    }
}
