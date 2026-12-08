using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies whether the anomaly detector is currently active. To change its status, use the enabled parameter in the UpdateLogAnomalyDetector operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnomalyDetectorStatus>))]
public sealed class AnomalyDetectorStatus : OpenStringEnum<AnomalyDetectorStatus>
{
    private AnomalyDetectorStatus(string value) : base(value)
    {
    }

    public static readonly AnomalyDetectorStatus Initializing = new("INITIALIZING");

    public static readonly AnomalyDetectorStatus Training = new("TRAINING");

    public static readonly AnomalyDetectorStatus Analyzing = new("ANALYZING");

    public static readonly AnomalyDetectorStatus Failed = new("FAILED");

    public static readonly AnomalyDetectorStatus Deleted = new("DELETED");

    public static readonly AnomalyDetectorStatus Paused = new("PAUSED");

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
