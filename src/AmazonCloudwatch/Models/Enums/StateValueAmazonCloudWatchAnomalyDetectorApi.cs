using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of the anomaly detector's training.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateValueAmazonCloudWatchAnomalyDetectorApi>))]
public sealed class StateValueAmazonCloudWatchAnomalyDetectorApi : OpenStringEnum<StateValueAmazonCloudWatchAnomalyDetectorApi>
{
    private StateValueAmazonCloudWatchAnomalyDetectorApi(string value) : base(value)
    {
    }

    public static readonly StateValueAmazonCloudWatchAnomalyDetectorApi PendingTraining = new("PENDING_TRAINING");

    public static readonly StateValueAmazonCloudWatchAnomalyDetectorApi TrainedInsufficientData = new(
        "TRAINED_INSUFFICIENT_DATA");

    public static readonly StateValueAmazonCloudWatchAnomalyDetectorApi Trained = new("TRAINED");

    public TResult Match<TResult>(Func<TResult> onPendingTraining,
        Func<TResult> onTrainedInsufficientData,
        Func<TResult> onTrained,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingTraining => onPendingTraining(),
            _ when this == TrainedInsufficientData => onTrainedInsufficientData(),
            _ when this == Trained => onTrained(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingTraining,
        Action onTrainedInsufficientData,
        Action onTrained,
        Action<string> otherwise)
    {
        if (this == PendingTraining) onPendingTraining();
        else if (this == TrainedInsufficientData) onTrainedInsufficientData();
        else if (this == Trained) onTrained();
        else otherwise(Value);
    }
}
