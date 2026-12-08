using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CanaryRequestUpdateCanary
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public CanaryCodeInput? Code { get; init; }

    /// <summary>
    /// The ARN of the IAM role to be used to run the canary. This role must already exist, and must include lambda.amazonaws.com as a principal in the trust policy. The role must also have the following permissions: s3:PutObject s3:GetBucketLocation s3:ListAllMyBuckets cloudwatch:PutMetricData logs:CreateLogGroup logs:CreateLogStream logs:CreateLogStream
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// Specifies the runtime version to use for the canary. For a list of valid runtime versions and for more information about runtime versions, see Canary Runtime Versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeVersion")]
    public string? RuntimeVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public CanaryScheduleInput? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfig")]
    public CanaryRunConfigInput? RunConfig { get; init; }

    /// <summary>
    /// The number of days to retain data about successful runs of this canary. This setting affects the range of information returned by GetCanaryRuns, as well as the range of information displayed in the Synthetics console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessRetentionPeriodInDays")]
    public int? SuccessRetentionPeriodInDays { get; init; }

    /// <summary>
    /// The number of days to retain data about failed runs of this canary. This setting affects the range of information returned by GetCanaryRuns, as well as the range of information displayed in the Synthetics console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureRetentionPeriodInDays")]
    public int? FailureRetentionPeriodInDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfig")]
    public VpcConfigInput? VpcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisualReference")]
    public VisualReferenceInput? VisualReference { get; init; }

    /// <summary>
    /// The location in Amazon S3 where Synthetics stores artifacts from the test runs of this canary. Artifacts include the log file, screenshots, and HAR files. The name of the Amazon S3 bucket can't include a period (.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArtifactS3Location")]
    public string? ArtifactS3Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArtifactConfig")]
    public ArtifactConfigInput? ArtifactConfig { get; init; }

    /// <summary>
    /// Specifies whether to also delete the Lambda functions and layers used by this canary when the canary is deleted. If the value of this parameter is OFF, then the value of the DeleteLambda parameter of the DeleteCanary operation determines whether the Lambda functions and layers will be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedResourceCleanup")]
    public ProvisionedResourceCleanupCanaryRequestUpdateCanary? ProvisionedResourceCleanup { get; init; }

    /// <summary>
    /// Update the existing canary using the updated configurations from the DryRun associated with the DryRunId. When you use the dryRunId field when updating a canary, the only other field you can provide is the Schedule. Adding any other field will thrown an exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRunId")]
    public string? DryRunId { get; init; }

    /// <summary>
    /// A list of visual reference configurations for the canary, one for each browser type that the canary is configured to run on. Visual references are used for visual monitoring comparisons. syn-nodejs-puppeteer-11.0 and above, and syn-nodejs-playwright-3.0 and above, only supports visualReferences. visualReference field is not supported. Versions older than syn-nodejs-puppeteer-11.0 supports both visualReference and visualReferences for backward compatibility. It is recommended to use visualReferences for consistency and future compatibility. For multibrowser visual monitoring, you can update the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisualReferences")]
    public IReadOnlyList<VisualReferenceInput>? VisualReferences { get; init; }

    /// <summary>
    /// A structure that specifies the browser type to use for a canary run. CloudWatch Synthetics supports running canaries on both CHROME and FIREFOX browsers. If not specified, browserConfigs defaults to Chrome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserConfigs")]
    public IReadOnlyList<BrowserConfig>? BrowserConfigs { get; init; }

    /// <summary>
    /// A list of locations (Amazon Web Services Regions) to add as replicas for the canary. Each location specifies a Region and optional VPC configuration for the replica. You can add up to 50 replica locations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddReplicaLocations")]
    public IReadOnlyList<AddReplicaLocationInput>? AddReplicaLocations { get; init; }

    /// <summary>
    /// A list of locations (Amazon Web Services Regions) to remove as replicas for the canary. You must specify at least one location to remove. All replicas can be removed in a single API call and you cannot remove the primary location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveReplicaLocations")]
    public IReadOnlyList<string>? RemoveReplicaLocations { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer-managed AWS Key Management Service (AWS KMS) key used to encrypt the canary's AWS Lambda function environment variables at rest. If you don't specify a value, the service uses an AWS-managed key. If you omit this parameter, the service retains the existing value. To revert to the AWS-managed key, set this parameter to an empty string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CanaryRequestUpdateCanary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && RuntimeVersion.ValueEquals(other.RuntimeVersion)
            && Schedule.ValueEquals(other.Schedule)
            && RunConfig.ValueEquals(other.RunConfig)
            && SuccessRetentionPeriodInDays.ValueEquals(other.SuccessRetentionPeriodInDays)
            && FailureRetentionPeriodInDays.ValueEquals(other.FailureRetentionPeriodInDays)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && VisualReference.ValueEquals(other.VisualReference)
            && ArtifactS3Location.ValueEquals(other.ArtifactS3Location)
            && ArtifactConfig.ValueEquals(other.ArtifactConfig)
            && ProvisionedResourceCleanup.ValueEquals(other.ProvisionedResourceCleanup)
            && DryRunId.ValueEquals(other.DryRunId)
            && VisualReferences.ValueEquals(other.VisualReferences)
            && BrowserConfigs.ValueEquals(other.BrowserConfigs)
            && AddReplicaLocations.ValueEquals(other.AddReplicaLocations)
            && RemoveReplicaLocations.ValueEquals(other.RemoveReplicaLocations)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(RuntimeVersion);
        hash.AddValue(Schedule);
        hash.AddValue(RunConfig);
        hash.AddValue(SuccessRetentionPeriodInDays);
        hash.AddValue(FailureRetentionPeriodInDays);
        hash.AddValue(VpcConfig);
        hash.AddValue(VisualReference);
        hash.AddValue(ArtifactS3Location);
        hash.AddValue(ArtifactConfig);
        hash.AddValue(ProvisionedResourceCleanup);
        hash.AddValue(DryRunId);
        hash.AddValue(VisualReferences);
        hash.AddValue(BrowserConfigs);
        hash.AddValue(AddReplicaLocations);
        hash.AddValue(RemoveReplicaLocations);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
