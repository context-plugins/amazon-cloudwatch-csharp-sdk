using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Use this parameter to specify the log group class for this log group. There are four classes: The Standard log class supports all CloudWatch Logs features. The Infrequent Access log class supports a subset of CloudWatch Logs features and incurs lower costs. The Essentials log class supports a subset of CloudWatch Logs features and incurs lower costs. Use the Delivery log class only for delivering Lambda logs to store in Amazon S3 or Amazon Data Firehose. Log events in log groups in the Delivery class are kept in CloudWatch Logs for only one day. This log class doesn't offer rich CloudWatch Log
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogGroupClass>))]
public sealed class LogGroupClass : OpenStringEnum<LogGroupClass>
{
    private LogGroupClass(string value) : base(value)
    {
    }

    public static readonly LogGroupClass Standard = new("STANDARD");

    public static readonly LogGroupClass InfrequentAccess = new("INFREQUENT_ACCESS");

    public static readonly LogGroupClass Delivery = new("DELIVERY");

    public static readonly LogGroupClass Essentials = new("ESSENTIALS");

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
