using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchOperationsApi>))]
public sealed class XAmzTargetAmazonCloudWatchOperationsApi : OpenStringEnum<XAmzTargetAmazonCloudWatchOperationsApi>
{
    private XAmzTargetAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchOperationsApi Logs20140328FilterLogEvents = new(
        "Logs_20140328.FilterLogEvents");

    public TResult Match<TResult>(Func<TResult> onLogs20140328FilterLogEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328FilterLogEvents => onLogs20140328FilterLogEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328FilterLogEvents, Action<string> otherwise)
    {
        if (this == Logs20140328FilterLogEvents) onLogs20140328FilterLogEvents();
        else otherwise(Value);
    }
}
