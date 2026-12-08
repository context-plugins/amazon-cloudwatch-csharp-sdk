using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Use this parameter to limit the results to only those log groups in the specified log group class. If you omit this parameter, log groups of all classes can be returned. If you specify either INFREQUENT_ACCESS or ESSENTIALS, the results include log groups in both the Infrequent Access and Essentials log classes. Specifies the log group class for this log group. There are four classes: The Standard log class supports all CloudWatch Logs features. The Infrequent Access log class supports a subset of CloudWatch Logs features and incurs lower costs. The Essentials log class supports a subset of Cl
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogGroupClassDescribeLogGroupsRequest>))]
public sealed class LogGroupClassDescribeLogGroupsRequest : OpenStringEnum<LogGroupClassDescribeLogGroupsRequest>
{
    private LogGroupClassDescribeLogGroupsRequest(string value) : base(value)
    {
    }

    public static readonly LogGroupClassDescribeLogGroupsRequest Standard = new("STANDARD");

    public static readonly LogGroupClassDescribeLogGroupsRequest InfrequentAccess = new("INFREQUENT_ACCESS");

    public static readonly LogGroupClassDescribeLogGroupsRequest Delivery = new("DELIVERY");

    public static readonly LogGroupClassDescribeLogGroupsRequest Essentials = new("ESSENTIALS");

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
