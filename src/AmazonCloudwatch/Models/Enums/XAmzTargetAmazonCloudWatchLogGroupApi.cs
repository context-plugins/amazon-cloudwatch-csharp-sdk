using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchLogGroupApi>))]
public sealed class XAmzTargetAmazonCloudWatchLogGroupApi : OpenStringEnum<XAmzTargetAmazonCloudWatchLogGroupApi>
{
    private XAmzTargetAmazonCloudWatchLogGroupApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchLogGroupApi Logs20140328CreateLogGroup = new(
        "Logs_20140328.CreateLogGroup");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateLogGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateLogGroup => onLogs20140328CreateLogGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateLogGroup, Action<string> otherwise)
    {
        if (this == Logs20140328CreateLogGroup) onLogs20140328CreateLogGroup();
        else otherwise(Value);
    }
}
