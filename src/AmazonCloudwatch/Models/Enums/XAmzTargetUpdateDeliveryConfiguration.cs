using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDeliveryConfiguration>))]
public sealed class XAmzTargetUpdateDeliveryConfiguration : OpenStringEnum<XAmzTargetUpdateDeliveryConfiguration>
{
    private XAmzTargetUpdateDeliveryConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDeliveryConfiguration Logs20140328UpdateDeliveryConfiguration = new(
        "Logs_20140328.UpdateDeliveryConfiguration");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UpdateDeliveryConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UpdateDeliveryConfiguration => onLogs20140328UpdateDeliveryConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UpdateDeliveryConfiguration, Action<string> otherwise)
    {
        if (this == Logs20140328UpdateDeliveryConfiguration) onLogs20140328UpdateDeliveryConfiguration();
        else otherwise(Value);
    }
}
