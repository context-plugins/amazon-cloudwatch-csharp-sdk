using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogAnomalyDetector>))]
public sealed class XAmzTargetGetLogAnomalyDetector : OpenStringEnum<XAmzTargetGetLogAnomalyDetector>
{
    private XAmzTargetGetLogAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogAnomalyDetector Logs20140328GetLogAnomalyDetector = new(
        "Logs_20140328.GetLogAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogAnomalyDetector, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogAnomalyDetector => onLogs20140328GetLogAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogAnomalyDetector, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogAnomalyDetector) onLogs20140328GetLogAnomalyDetector();
        else otherwise(Value);
    }
}
