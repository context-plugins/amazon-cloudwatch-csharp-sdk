using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDeliveryDestinations>))]
public sealed class XAmzTargetDescribeDeliveryDestinations : OpenStringEnum<XAmzTargetDescribeDeliveryDestinations>
{
    private XAmzTargetDescribeDeliveryDestinations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDeliveryDestinations Logs20140328DescribeDeliveryDestinations = new(
        "Logs_20140328.DescribeDeliveryDestinations");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeDeliveryDestinations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeDeliveryDestinations => onLogs20140328DescribeDeliveryDestinations(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeDeliveryDestinations, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeDeliveryDestinations) onLogs20140328DescribeDeliveryDestinations();
        else otherwise(Value);
    }
}
