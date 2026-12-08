using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDelivery>))]
public sealed class XAmzTargetDeleteDelivery : OpenStringEnum<XAmzTargetDeleteDelivery>
{
    private XAmzTargetDeleteDelivery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDelivery Logs20140328DeleteDelivery = new("Logs_20140328.DeleteDelivery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDelivery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteDelivery => onLogs20140328DeleteDelivery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDelivery, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDelivery) onLogs20140328DeleteDelivery();
        else otherwise(Value);
    }
}
