using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeliverySource>))]
public sealed class XAmzTargetGetDeliverySource : OpenStringEnum<XAmzTargetGetDeliverySource>
{
    private XAmzTargetGetDeliverySource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeliverySource Logs20140328GetDeliverySource = new(
        "Logs_20140328.GetDeliverySource");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetDeliverySource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetDeliverySource => onLogs20140328GetDeliverySource(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetDeliverySource, Action<string> otherwise)
    {
        if (this == Logs20140328GetDeliverySource) onLogs20140328GetDeliverySource();
        else otherwise(Value);
    }
}
