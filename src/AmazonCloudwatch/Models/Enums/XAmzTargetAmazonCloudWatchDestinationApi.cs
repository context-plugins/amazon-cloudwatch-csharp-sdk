using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDestinationApi>))]
public sealed class XAmzTargetAmazonCloudWatchDestinationApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDestinationApi>
{
    private XAmzTargetAmazonCloudWatchDestinationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDestinationApi Logs20140328DeleteDestination = new(
        "Logs_20140328.DeleteDestination");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteDestination => onLogs20140328DeleteDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDestination, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDestination) onLogs20140328DeleteDestination();
        else otherwise(Value);
    }
}
