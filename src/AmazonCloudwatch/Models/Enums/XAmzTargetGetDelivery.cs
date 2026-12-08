using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDelivery>))]
public sealed class XAmzTargetGetDelivery : OpenStringEnum<XAmzTargetGetDelivery>
{
    private XAmzTargetGetDelivery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDelivery Logs20140328GetDelivery = new("Logs_20140328.GetDelivery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetDelivery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetDelivery => onLogs20140328GetDelivery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetDelivery, Action<string> otherwise)
    {
        if (this == Logs20140328GetDelivery) onLogs20140328GetDelivery();
        else otherwise(Value);
    }
}
