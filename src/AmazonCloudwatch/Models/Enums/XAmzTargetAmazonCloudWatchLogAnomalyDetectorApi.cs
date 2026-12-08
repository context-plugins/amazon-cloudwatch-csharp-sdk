using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi>))]
public sealed class XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi : OpenStringEnum<XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi>
{
    private XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi Logs20140328CreateLogAnomalyDetector = new(
        "Logs_20140328.CreateLogAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateLogAnomalyDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateLogAnomalyDetector => onLogs20140328CreateLogAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateLogAnomalyDetector, Action<string> otherwise)
    {
        if (this == Logs20140328CreateLogAnomalyDetector) onLogs20140328CreateLogAnomalyDetector();
        else otherwise(Value);
    }
}
