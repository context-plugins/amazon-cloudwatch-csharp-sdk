using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the delivery source. A delivery source can have the status ACTIVE or INACTIVE. Note: This value is defined for selective log types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchDeliverySourceApi>))]
public sealed class StatusAmazonCloudWatchDeliverySourceApi : OpenStringEnum<StatusAmazonCloudWatchDeliverySourceApi>
{
    private StatusAmazonCloudWatchDeliverySourceApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchDeliverySourceApi Active = new("ACTIVE");

    public static readonly StatusAmazonCloudWatchDeliverySourceApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
