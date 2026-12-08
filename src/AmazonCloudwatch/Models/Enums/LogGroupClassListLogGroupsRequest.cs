using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Use this parameter to limit the results to only those log groups in the specified log group class. If you omit this parameter, log groups of all classes can be returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogGroupClassListLogGroupsRequest>))]
public sealed class LogGroupClassListLogGroupsRequest : OpenStringEnum<LogGroupClassListLogGroupsRequest>
{
    private LogGroupClassListLogGroupsRequest(string value) : base(value)
    {
    }

    public static readonly LogGroupClassListLogGroupsRequest Standard = new("STANDARD");

    public static readonly LogGroupClassListLogGroupsRequest InfrequentAccess = new("INFREQUENT_ACCESS");

    public static readonly LogGroupClassListLogGroupsRequest Delivery = new("DELIVERY");

    public static readonly LogGroupClassListLogGroupsRequest Essentials = new("ESSENTIALS");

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
