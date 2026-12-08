using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CanaryDryRunStartRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public CanaryCodeInput? Code { get; init; }

    /// <summary>
    /// Specifies the runtime version to use for the canary. For a list of valid runtime versions and for more information about runtime versions, see Canary Runtime Versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeVersion")]
    public string? RuntimeVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfig")]
    public CanaryRunConfigInput? RunConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfig")]
    public VpcConfigInput? VpcConfig { get; init; }

    /// <summary>
    /// The ARN of the IAM role to be used to run the canary. This role must already exist, and must include lambda.amazonaws.com as a principal in the trust policy. The role must also have the following permissions:
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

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
    /// Specifies whether to also delete the Lambda functions and layers used by this canary when the canary is deleted. If you omit this parameter, the default of AUTOMATIC is used, which means that the Lambda functions and layers will be deleted when the canary is deleted. If the value of this parameter is OFF, then the value of the DeleteLambda parameter of the DeleteCanary operation determines whether the Lambda functions and layers will be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedResourceCleanup")]
    public ProvisionedResourceCleanupCanaryDryRunStartRequest? ProvisionedResourceCleanup { get; init; }

    /// <summary>
    /// A structure that specifies the browser type to use for a canary run. CloudWatch Synthetics supports running canaries on both CHROME and FIREFOX browsers. If not specified, browserConfigs defaults to Chrome.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserConfigs")]
    public IReadOnlyList<BrowserConfig>? BrowserConfigs { get; init; }

    /// <summary>
    /// A list of visual reference configurations for the canary, one for each browser type that the canary is configured to run on. Visual references are used for visual monitoring comparisons. syn-nodejs-puppeteer-11.0 and above, and syn-nodejs-playwright-3.0 and above, only supports visualReferences. visualReference field is not supported. Versions older than syn-nodejs-puppeteer-11.0 supports both visualReference and visualReferences for backward compatibility. It is recommended to use visualReferences for consistency and future compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisualReferences")]
    public IReadOnlyList<VisualReferenceInput>? VisualReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CanaryDryRunStartRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && RuntimeVersion.ValueEquals(other.RuntimeVersion)
            && RunConfig.ValueEquals(other.RunConfig)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && SuccessRetentionPeriodInDays.ValueEquals(other.SuccessRetentionPeriodInDays)
            && FailureRetentionPeriodInDays.ValueEquals(other.FailureRetentionPeriodInDays)
            && VisualReference.ValueEquals(other.VisualReference)
            && ArtifactS3Location.ValueEquals(other.ArtifactS3Location)
            && ArtifactConfig.ValueEquals(other.ArtifactConfig)
            && ProvisionedResourceCleanup.ValueEquals(other.ProvisionedResourceCleanup)
            && BrowserConfigs.ValueEquals(other.BrowserConfigs)
            && VisualReferences.ValueEquals(other.VisualReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(RuntimeVersion);
        hash.AddValue(RunConfig);
        hash.AddValue(VpcConfig);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(SuccessRetentionPeriodInDays);
        hash.AddValue(FailureRetentionPeriodInDays);
        hash.AddValue(VisualReference);
        hash.AddValue(ArtifactS3Location);
        hash.AddValue(ArtifactConfig);
        hash.AddValue(ProvisionedResourceCleanup);
        hash.AddValue(BrowserConfigs);
        hash.AddValue(VisualReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
