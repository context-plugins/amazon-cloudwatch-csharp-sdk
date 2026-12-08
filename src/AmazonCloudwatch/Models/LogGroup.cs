using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record LogGroup
{
    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// The creation time of the log group, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTime")]
    public int? CreationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionInDays")]
    public int? RetentionInDays { get; init; }

    /// <summary>
    /// The number of metric filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricFilterCount")]
    public int? MetricFilterCount { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the log group. This version of the ARN includes a trailing :* after the log group name. Use this version to refer to the ARN in IAM policies when specifying permissions for most API actions. The exception is when specifying permissions for TagResource, UntagResource, and ListTagsForResource. The permissions for those three actions require the ARN version that doesn't include a trailing :*.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The number of bytes stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storedBytes")]
    public int? StoredBytes { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key to use when encrypting log data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Displays whether this log group has a protection policy, or whether it had one in the past. For more information, see PutDataProtectionPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataProtectionStatus")]
    public DataProtectionStatus? DataProtectionStatus { get; init; }

    /// <summary>
    /// Displays all the properties that this log group has inherited from account-level settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inheritedProperties")]
    public IReadOnlyList<InheritedProperty>? InheritedProperties { get; init; }

    /// <summary>
    /// This specifies the log group class for this log group. There are four classes: The Standard log class supports all CloudWatch Logs features. The Infrequent Access log class supports a subset of CloudWatch Logs features and incurs lower costs. The Essentials log class supports a subset of CloudWatch Logs features and incurs lower costs. Use the Delivery log class only for delivering Lambda logs to store in Amazon S3 or Amazon Data Firehose. Log events in log groups in the Delivery class are kept in CloudWatch Logs for only one day. This log class doesn't offer rich CloudWatch Logs capabilities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupClass")]
    public LogGroupClassLogGroup? LogGroupClass { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the log group. This version of the ARN doesn't include a trailing :* after the log group name. Use this version to refer to the ARN in the following situations: In the logGroupIdentifier input field in many CloudWatch Logs APIs. In the resourceArn field in tagging APIs In IAM policies, when specifying permissions for TagResource, UntagResource, and ListTagsForResource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupArn")]
    public string? LogGroupArn { get; init; }

    /// <summary>
    /// Indicates whether deletion protection is enabled for this log group. When enabled, deletion protection blocks all deletion operations until it is explicitly disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtectionEnabled")]
    public bool? DeletionProtectionEnabled { get; init; }

    /// <summary>
    /// Indicates whether bearer token authentication is enabled for this log group. When enabled, bearer token authentication is allowed on operations until it is explicitly disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearerTokenAuthenticationEnabled")]
    public bool? BearerTokenAuthenticationEnabled { get; init; }

    /// <summary>
    /// The name of the account-level retention policy that determines the retention period of this log group. This field is returned only when an account-level retention policy applies to the log group. When it is returned, retentionInDays shows the retention period from that policy instead of the retention period set on the log group. If the policy specifies that log events never expire, retentionInDays is not returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionPolicyName")]
    public string? RetentionPolicyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LogGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogGroupName.ValueEquals(other.LogGroupName)
            && CreationTime.ValueEquals(other.CreationTime)
            && RetentionInDays.ValueEquals(other.RetentionInDays)
            && MetricFilterCount.ValueEquals(other.MetricFilterCount)
            && Arn.ValueEquals(other.Arn)
            && StoredBytes.ValueEquals(other.StoredBytes)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DataProtectionStatus.ValueEquals(other.DataProtectionStatus)
            && InheritedProperties.ValueEquals(other.InheritedProperties)
            && LogGroupClass.ValueEquals(other.LogGroupClass)
            && LogGroupArn.ValueEquals(other.LogGroupArn)
            && DeletionProtectionEnabled.ValueEquals(other.DeletionProtectionEnabled)
            && BearerTokenAuthenticationEnabled.ValueEquals(other.BearerTokenAuthenticationEnabled)
            && RetentionPolicyName.ValueEquals(other.RetentionPolicyName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogGroupName);
        hash.AddValue(CreationTime);
        hash.AddValue(RetentionInDays);
        hash.AddValue(MetricFilterCount);
        hash.AddValue(Arn);
        hash.AddValue(StoredBytes);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DataProtectionStatus);
        hash.AddValue(InheritedProperties);
        hash.AddValue(LogGroupClass);
        hash.AddValue(LogGroupArn);
        hash.AddValue(DeletionProtectionEnabled);
        hash.AddValue(BearerTokenAuthenticationEnabled);
        hash.AddValue(RetentionPolicyName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
