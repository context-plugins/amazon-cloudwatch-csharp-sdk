using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLogAnomalyDetector>))]
public sealed class XAmzTargetDeleteLogAnomalyDetector : OpenStringEnum<XAmzTargetDeleteLogAnomalyDetector>
{
    private XAmzTargetDeleteLogAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLogAnomalyDetector Logs20140328DeleteLogAnomalyDetector = new(
        "Logs_20140328.DeleteLogAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteLogAnomalyDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteLogAnomalyDetector => onLogs20140328DeleteLogAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteLogAnomalyDetector, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteLogAnomalyDetector) onLogs20140328DeleteLogAnomalyDetector();
        else otherwise(Value);
    }
}
