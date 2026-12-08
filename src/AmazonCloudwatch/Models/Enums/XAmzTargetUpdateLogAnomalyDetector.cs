using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLogAnomalyDetector>))]
public sealed class XAmzTargetUpdateLogAnomalyDetector : OpenStringEnum<XAmzTargetUpdateLogAnomalyDetector>
{
    private XAmzTargetUpdateLogAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLogAnomalyDetector Logs20140328UpdateLogAnomalyDetector = new(
        "Logs_20140328.UpdateLogAnomalyDetector");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UpdateLogAnomalyDetector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UpdateLogAnomalyDetector => onLogs20140328UpdateLogAnomalyDetector(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UpdateLogAnomalyDetector, Action<string> otherwise)
    {
        if (this == Logs20140328UpdateLogAnomalyDetector) onLogs20140328UpdateLogAnomalyDetector();
        else otherwise(Value);
    }
}
