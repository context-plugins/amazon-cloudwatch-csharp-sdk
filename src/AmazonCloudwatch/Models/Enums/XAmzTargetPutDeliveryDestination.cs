using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDeliveryDestination>))]
public sealed class XAmzTargetPutDeliveryDestination : OpenStringEnum<XAmzTargetPutDeliveryDestination>
{
    private XAmzTargetPutDeliveryDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDeliveryDestination Logs20140328PutDeliveryDestination = new(
        "Logs_20140328.PutDeliveryDestination");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDeliveryDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDeliveryDestination => onLogs20140328PutDeliveryDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDeliveryDestination, Action<string> otherwise)
    {
        if (this == Logs20140328PutDeliveryDestination) onLogs20140328PutDeliveryDestination();
        else otherwise(Value);
    }
}
