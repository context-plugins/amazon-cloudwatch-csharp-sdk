using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Canary
{
    /// <summary>
    /// The unique ID of this canary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the canary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public CanaryCodeOutput? Code { get; init; }

    /// <summary>
    /// The ARN of the IAM role used to run the canary. This role must include lambda.amazonaws.com as a principal in the trust policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public CanaryScheduleOutput? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfig")]
    public CanaryRunConfigOutput? RunConfig { get; init; }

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
    [JsonPropertyName("Status")]
    public CanaryStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeline")]
    public CanaryTimeline? Timeline { get; init; }

    /// <summary>
    /// The location in Amazon S3 where Synthetics stores artifacts from the runs of this canary. Artifacts include the log file, screenshots, and HAR files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArtifactS3Location")]
    public string? ArtifactS3Location { get; init; }

    /// <summary>
    /// The ARN of the Lambda function that is used as your canary's engine. For more information about Lambda ARN format, see Resources and Conditions for Lambda Actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineArn")]
    public string? EngineArn { get; init; }

    /// <summary>
    /// Specifies the runtime version to use for the canary. For more information about runtime versions, see Canary Runtime Versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeVersion")]
    public string? RuntimeVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfig")]
    public VpcConfigOutput? VpcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisualReference")]
    public VisualReferenceOutput? VisualReference { get; init; }

    /// <summary>
    /// Specifies whether to also delete the Lambda functions and layers used by this canary when the canary is deleted. If it is AUTOMATIC, the Lambda functions and layers will be deleted when the canary is deleted. If the value of this parameter is OFF, then the value of the DeleteLambda parameter of the DeleteCanary operation determines whether the Lambda functions and layers will be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedResourceCleanup")]
    public ProvisionedResourceCleanup? ProvisionedResourceCleanup { get; init; }

    /// <summary>
    /// A structure that specifies the browser type to use for a canary run. CloudWatch Synthetics supports running canaries on both CHROME and FIREFOX browsers. If not specified, browserConfigs defaults to Chrome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserConfigs")]
    public IReadOnlyList<BrowserConfig>? BrowserConfigs { get; init; }

    /// <summary>
    /// A list of engine configurations for the canary, one for each browser type that the canary is configured to run on. All runtime versions syn-nodejs-puppeteer-11.0 and above, and syn-nodejs-playwright-3.0 and above, use engineConfigs only. You can no longer use engineArn in these versions. Runtime versions older than syn-nodejs-puppeteer-11.0 and syn-nodejs-playwright-3.0 continue to support engineArn to ensure backward compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineConfigs")]
    public IReadOnlyList<EngineConfig>? EngineConfigs { get; init; }

    /// <summary>
    /// A list of visual reference configurations for the canary, one for each browser type that the canary is configured to run on. Visual references are used for visual monitoring comparisons. syn-nodejs-puppeteer-11.0 and above, and syn-nodejs-playwright-3.0 and above, only supports visualReferences. visualReference field is not supported. Versions older than syn-nodejs-puppeteer-11.0 supports both visualReference and visualReferences for backward compatibility. It is recommended to use visualReferences for consistency and future compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisualReferences")]
    public IReadOnlyList<VisualReferenceOutput>? VisualReferences { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiLocationConfig")]
    public MultiLocationConfig? MultiLocationConfig { get; init; }

    /// <summary>
    /// The list of key-value pairs that are associated with the canary.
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
    public ArtifactConfigOutput? ArtifactConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer-managed AWS Key Management Service (AWS KMS) key used to encrypt the canary's AWS Lambda function environment variables at rest. If you don't specify a value, the service uses an AWS-managed key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRunConfig")]
    public DryRunConfigOutput? DryRunConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Canary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Code.ValueEquals(other.Code)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Schedule.ValueEquals(other.Schedule)
            && RunConfig.ValueEquals(other.RunConfig)
            && SuccessRetentionPeriodInDays.ValueEquals(other.SuccessRetentionPeriodInDays)
            && FailureRetentionPeriodInDays.ValueEquals(other.FailureRetentionPeriodInDays)
            && Status.ValueEquals(other.Status)
            && Timeline.ValueEquals(other.Timeline)
            && ArtifactS3Location.ValueEquals(other.ArtifactS3Location)
            && EngineArn.ValueEquals(other.EngineArn)
            && RuntimeVersion.ValueEquals(other.RuntimeVersion)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && VisualReference.ValueEquals(other.VisualReference)
            && ProvisionedResourceCleanup.ValueEquals(other.ProvisionedResourceCleanup)
            && BrowserConfigs.ValueEquals(other.BrowserConfigs)
            && EngineConfigs.ValueEquals(other.EngineConfigs)
            && VisualReferences.ValueEquals(other.VisualReferences)
            && MultiLocationConfig.ValueEquals(other.MultiLocationConfig)
            && Tags.ValueEquals(other.Tags)
            && ArtifactConfig.ValueEquals(other.ArtifactConfig)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && DryRunConfig.ValueEquals(other.DryRunConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Code);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Schedule);
        hash.AddValue(RunConfig);
        hash.AddValue(SuccessRetentionPeriodInDays);
        hash.AddValue(FailureRetentionPeriodInDays);
        hash.AddValue(Status);
        hash.AddValue(Timeline);
        hash.AddValue(ArtifactS3Location);
        hash.AddValue(EngineArn);
        hash.AddValue(RuntimeVersion);
        hash.AddValue(VpcConfig);
        hash.AddValue(VisualReference);
        hash.AddValue(ProvisionedResourceCleanup);
        hash.AddValue(BrowserConfigs);
        hash.AddValue(EngineConfigs);
        hash.AddValue(VisualReferences);
        hash.AddValue(MultiLocationConfig);
        hash.AddValue(Tags);
        hash.AddValue(ArtifactConfig);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(DryRunConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
