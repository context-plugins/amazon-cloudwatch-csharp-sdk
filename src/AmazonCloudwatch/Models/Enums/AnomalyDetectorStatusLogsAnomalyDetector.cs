using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies the current status of the anomaly detector. To pause an anomaly detector, use the enabled parameter in the UpdateLogAnomalyDetector operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnomalyDetectorStatusLogsAnomalyDetector>))]
public sealed class AnomalyDetectorStatusLogsAnomalyDetector : OpenStringEnum<AnomalyDetectorStatusLogsAnomalyDetector>
{
    private AnomalyDetectorStatusLogsAnomalyDetector(string value) : base(value)
    {
    }

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Initializing = new("INITIALIZING");

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Training = new("TRAINING");

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Analyzing = new("ANALYZING");

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Failed = new("FAILED");

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Deleted = new("DELETED");

    public static readonly AnomalyDetectorStatusLogsAnomalyDetector Paused = new("PAUSED");

    public TResult Match<TResult>(Func<TResult> onInitializing,
        Func<TResult> onTraining,
        Func<TResult> onAnalyzing,
        Func<TResult> onFailed,
        Func<TResult> onDeleted,
        Func<TResult> onPaused,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initializing => onInitializing(),
            _ when this == Training => onTraining(),
            _ when this == Analyzing => onAnalyzing(),
            _ when this == Failed => onFailed(),
            _ when this == Deleted => onDeleted(),
            _ when this == Paused => onPaused(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializing,
        Action onTraining,
        Action onAnalyzing,
        Action onFailed,
        Action onDeleted,
        Action onPaused,
        Action<string> otherwise)
    {
        if (this == Initializing) onInitializing();
        else if (this == Training) onTraining();
        else if (this == Analyzing) onAnalyzing();
        else if (this == Failed) onFailed();
        else if (this == Deleted) onDeleted();
        else if (this == Paused) onPaused();
        else otherwise(Value);
    }
}
