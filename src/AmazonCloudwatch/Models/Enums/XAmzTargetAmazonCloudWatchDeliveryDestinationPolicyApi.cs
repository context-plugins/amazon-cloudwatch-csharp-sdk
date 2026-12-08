using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi>))]
public sealed class XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi>
{
    private XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi Logs20140328DeleteDeliveryDestinationPolicy = new(
        "Logs_20140328.DeleteDeliveryDestinationPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDeliveryDestinationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Logs20140328DeleteDeliveryDestinationPolicy => onLogs20140328DeleteDeliveryDestinationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDeliveryDestinationPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDeliveryDestinationPolicy) onLogs20140328DeleteDeliveryDestinationPolicy();
        else otherwise(Value);
    }
}
