using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchLogStreamApi>))]
public sealed class XAmzTargetAmazonCloudWatchLogStreamApi : OpenStringEnum<XAmzTargetAmazonCloudWatchLogStreamApi>
{
    private XAmzTargetAmazonCloudWatchLogStreamApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchLogStreamApi Logs20140328CreateLogStream = new(
        "Logs_20140328.CreateLogStream");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateLogStream, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateLogStream => onLogs20140328CreateLogStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateLogStream, Action<string> otherwise)
    {
        if (this == Logs20140328CreateLogStream) onLogs20140328CreateLogStream();
        else otherwise(Value);
    }
}
