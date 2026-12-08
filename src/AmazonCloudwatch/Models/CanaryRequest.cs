using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CanaryRequest
{
    /// <summary>
    /// The name for this canary. Be sure to give it a descriptive name that distinguishes it from other canaries in your account. Do not include secrets or proprietary information in your canary names. The canary name makes up part of the canary ARN, and the ARN is included in outbound calls over the internet. For more information, see Security Considerations for Synthetics Canaries.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Code")]
    public required CanaryCodeInput Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location in Amazon S3 where Synthetics stores artifacts from the test runs of this canary. Artifacts include the log file, screenshots, and HAR files. The name of the Amazon S3 bucket can't include a period (.).
    /// </summary>
    [JsonPropertyName("ArtifactS3Location")]
    public required string ArtifactS3Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM role to be used to run the canary. This role must already exist, and must include lambda.amazonaws.com as a principal in the trust policy. The role must also have the following permissions: s3:PutObject s3:GetBucketLocation s3:ListAllMyBuckets cloudwatch:PutMetricData logs:CreateLogGroup logs:CreateLogStream logs:PutLogEvents
    /// </summary>
    [JsonPropertyName("ExecutionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Schedule")]
    public required CanaryScheduleInput Schedule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfig")]
    public CanaryRunConfigInput? RunConfig { get; init; }

    /// <summary>
    /// The number of days to retain data about successful runs of this canary. If you omit this field, the default of 31 days is used. The valid range is 1 to 455 days. This setting affects the range of information returned by GetCanaryRuns, as well as the range of information displayed in the Synthetics console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessRetentionPeriodInDays")]
    public int? SuccessRetentionPeriodInDays { get; init; }

    /// <summary>
    /// The number of days to retain data about failed runs of this canary. If you omit this field, the default of 31 days is used. The valid range is 1 to 455 days. This setting affects the range of information returned by GetCanaryRuns, as well as the range of information displayed in the Synthetics console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureRetentionPeriodInDays")]
    public int? FailureRetentionPeriodInDays { get; init; }

    /// <summary>
    /// Specifies the runtime version to use for the canary. For a list of valid runtime versions and more information about runtime versions, see Canary Runtime Versions.
    /// </summary>
    [JsonPropertyName("RuntimeVersion")]
    public required string RuntimeVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfig")]
    public VpcConfigInput? VpcConfig { get; init; }

    /// <summary>
    /// To have the tags that you apply to this canary also be applied to the Lambda function that the canary uses, specify this parameter with the value lambda-function. If you specify this parameter and don't specify any tags in the Tags parameter, the canary creation fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesToReplicateTags")]
    public IReadOnlyList<ResourcesToReplicateTag>? ResourcesToReplicateTags { get; init; }

    /// <summary>
    /// Specifies whether to also delete the Lambda functions and layers used by this canary when the canary is deleted. If you omit this parameter, the default of AUTOMATIC is used, which means that the Lambda functions and layers will be deleted when the canary is deleted. If the value of this parameter is OFF, then the value of the DeleteLambda parameter of the DeleteCanary operation determines whether the Lambda functions and layers will be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedResourceCleanup")]
    public ProvisionedResourceCleanupCanaryRequest? ProvisionedResourceCleanup { get; init; }

    /// <summary>
    /// CloudWatch Synthetics now supports multibrowser canaries for syn-nodejs-puppeteer-11.0 and syn-nodejs-playwright-3.0 runtimes. This feature allows you to run your canaries on both Firefox and Chrome browsers. To create a multibrowser canary, you need to specify the BrowserConfigs with a list of browsers you want to use. If not specified, browserConfigs defaults to Chrome.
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
    /// A list of key-value pairs to associate with the canary. You can associate as many as 50 tags with a canary. Tags can help you organize and categorize your resources. You can also use them to scope user permissions, by granting a user permission to access or change only the resources that have certain tag values. To have the tags that you apply to this canary also be applied to the Lambda function that the canary uses, specify this parameter with the value lambda-function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArtifactConfig")]
    public ArtifactConfigInput? ArtifactConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer-managed AWS Key Management Service (AWS KMS) key used to encrypt the canary's AWS Lambda function environment variables at rest. If you don't specify a value, the service uses an AWS-managed key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CanaryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Code.ValueEquals(other.Code)
            && ArtifactS3Location.ValueEquals(other.ArtifactS3Location)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Schedule.ValueEquals(other.Schedule)
            && RunConfig.ValueEquals(other.RunConfig)
            && SuccessRetentionPeriodInDays.ValueEquals(other.SuccessRetentionPeriodInDays)
            && FailureRetentionPeriodInDays.ValueEquals(other.FailureRetentionPeriodInDays)
            && RuntimeVersion.ValueEquals(other.RuntimeVersion)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && ResourcesToReplicateTags.ValueEquals(other.ResourcesToReplicateTags)
            && ProvisionedResourceCleanup.ValueEquals(other.ProvisionedResourceCleanup)
            && BrowserConfigs.ValueEquals(other.BrowserConfigs)
            && AddReplicaLocations.ValueEquals(other.AddReplicaLocations)
            && Tags.ValueEquals(other.Tags)
            && ArtifactConfig.ValueEquals(other.ArtifactConfig)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Code);
        hash.AddValue(ArtifactS3Location);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Schedule);
        hash.AddValue(RunConfig);
        hash.AddValue(SuccessRetentionPeriodInDays);
        hash.AddValue(FailureRetentionPeriodInDays);
        hash.AddValue(RuntimeVersion);
        hash.AddValue(VpcConfig);
        hash.AddValue(ResourcesToReplicateTags);
        hash.AddValue(ProvisionedResourceCleanup);
        hash.AddValue(BrowserConfigs);
        hash.AddValue(AddReplicaLocations);
        hash.AddValue(Tags);
        hash.AddValue(ArtifactConfig);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
