using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record LogsAnomalyDetector
{
    /// <summary>
    /// The ARN of the anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anomalyDetectorArn")]
    public string? AnomalyDetectorArn { get; init; }

    /// <summary>
    /// The name of the anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorName")]
    public string? DetectorName { get; init; }

    /// <summary>
    /// A list of the ARNs of the log groups that this anomaly detector watches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupArnList")]
    public IReadOnlyList<string>? LogGroupArnList { get; init; }

    /// <summary>
    /// Specifies how often the anomaly detector runs and look for anomalies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationFrequency")]
    public EvaluationFrequencyLogsAnomalyDetector? EvaluationFrequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterPattern")]
    public string? FilterPattern { get; init; }

    /// <summary>
    /// Specifies the current status of the anomaly detector. To pause an anomaly detector, use the enabled parameter in the UpdateLogAnomalyDetector operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anomalyDetectorStatus")]
    public AnomalyDetectorStatusLogsAnomalyDetector? AnomalyDetectorStatus { get; init; }

    /// <summary>
    /// The ARN of the KMS key assigned to this anomaly detector, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The date and time when this anomaly detector was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTimeStamp")]
    public int? CreationTimeStamp { get; init; }

    /// <summary>
    /// The date and time when this anomaly detector was most recently modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTimeStamp")]
    public int? LastModifiedTimeStamp { get; init; }

    /// <summary>
    /// The number of days used as the life cycle of anomalies. After this time, anomalies are automatically baselined and the anomaly detector model will treat new occurrences of similar event as normal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anomalyVisibilityTime")]
    public int? AnomalyVisibilityTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LogsAnomalyDetector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnomalyDetectorArn.ValueEquals(other.AnomalyDetectorArn)
            && DetectorName.ValueEquals(other.DetectorName)
            && LogGroupArnList.ValueEquals(other.LogGroupArnList)
            && EvaluationFrequency.ValueEquals(other.EvaluationFrequency)
            && FilterPattern.ValueEquals(other.FilterPattern)
            && AnomalyDetectorStatus.ValueEquals(other.AnomalyDetectorStatus)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && CreationTimeStamp.ValueEquals(other.CreationTimeStamp)
            && LastModifiedTimeStamp.ValueEquals(other.LastModifiedTimeStamp)
            && AnomalyVisibilityTime.ValueEquals(other.AnomalyVisibilityTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnomalyDetectorArn);
        hash.AddValue(DetectorName);
        hash.AddValue(LogGroupArnList);
        hash.AddValue(EvaluationFrequency);
        hash.AddValue(FilterPattern);
        hash.AddValue(AnomalyDetectorStatus);
        hash.AddValue(KmsKeyId);
        hash.AddValue(CreationTimeStamp);
        hash.AddValue(LastModifiedTimeStamp);
        hash.AddValue(AnomalyVisibilityTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
