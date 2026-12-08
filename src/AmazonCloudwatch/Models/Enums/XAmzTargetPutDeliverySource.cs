using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDeliverySource>))]
public sealed class XAmzTargetPutDeliverySource : OpenStringEnum<XAmzTargetPutDeliverySource>
{
    private XAmzTargetPutDeliverySource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDeliverySource Logs20140328PutDeliverySource = new(
        "Logs_20140328.PutDeliverySource");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDeliverySource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDeliverySource => onLogs20140328PutDeliverySource(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDeliverySource, Action<string> otherwise)
    {
        if (this == Logs20140328PutDeliverySource) onLogs20140328PutDeliverySource();
        else otherwise(Value);
    }
}
