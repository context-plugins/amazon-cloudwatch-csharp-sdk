using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The log group class for this log group. For details about the features supported by each log group class, see Log classes
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogGroupClassLogGroupSummary>))]
public sealed class LogGroupClassLogGroupSummary : OpenStringEnum<LogGroupClassLogGroupSummary>
{
    private LogGroupClassLogGroupSummary(string value) : base(value)
    {
    }

    public static readonly LogGroupClassLogGroupSummary Standard = new("STANDARD");

    public static readonly LogGroupClassLogGroupSummary InfrequentAccess = new("INFREQUENT_ACCESS");

    public static readonly LogGroupClassLogGroupSummary Delivery = new("DELIVERY");

    public static readonly LogGroupClassLogGroupSummary Essentials = new("ESSENTIALS");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onInfrequentAccess,
        Func<TResult> onDelivery,
        Func<TResult> onEssentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == InfrequentAccess => onInfrequentAccess(),
            _ when this == Delivery => onDelivery(),
            _ when this == Essentials => onEssentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onInfrequentAccess,
        Action onDelivery,
        Action onEssentials,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == InfrequentAccess) onInfrequentAccess();
        else if (this == Delivery) onDelivery();
        else if (this == Essentials) onEssentials();
        else otherwise(Value);
    }
}
