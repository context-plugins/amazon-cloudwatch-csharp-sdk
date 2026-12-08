using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetLogAnomalyDetectorResponse
{
    /// <summary>
    /// The name of the log anomaly detector
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detectorName")]
    public string? DetectorName { get; init; }

    /// <summary>
    /// An array of structures, where each structure contains the ARN of a log group associated with this anomaly detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupArnList")]
    public IReadOnlyList<string>? LogGroupArnList { get; init; }

    /// <summary>
    /// Specifies how often the anomaly detector runs and look for anomalies. Set this value according to the frequency that the log group receives new logs. For example, if the log group receives new log events every 10 minutes, then setting evaluationFrequency to FIFTEEN_MIN might be appropriate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationFrequency")]
    public EvaluationFrequencyVariantSefofo? EvaluationFrequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterPattern")]
    public string? FilterPattern { get; init; }

    /// <summary>
    /// Specifies whether the anomaly detector is currently active. To change its status, use the enabled parameter in the UpdateLogAnomalyDetector operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("anomalyDetectorStatus")]
    public AnomalyDetectorStatus? AnomalyDetectorStatus { get; init; }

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

    public virtual bool Equals(GetLogAnomalyDetectorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorName.ValueEquals(other.DetectorName)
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
