using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CanaryRun
{
    /// <summary>
    /// A unique ID that identifies this canary run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ID of the scheduled canary run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledRunId")]
    public string? ScheduledRunId { get; init; }

    /// <summary>
    /// The count in number of the retry attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryAttempt")]
    public int? RetryAttempt { get; init; }

    /// <summary>
    /// The name of the canary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public CanaryRunStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeline")]
    public CanaryRunTimeline? Timeline { get; init; }

    /// <summary>
    /// The location where the canary stored artifacts from the run. Artifacts include the log file, screenshots, and HAR files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArtifactS3Location")]
    public string? ArtifactS3Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRunConfig")]
    public CanaryDryRunConfigOutput? DryRunConfig { get; init; }

    /// <summary>
    /// The browser type associated with this canary run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserType")]
    public BrowserTypeCanaryRun? BrowserType { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where this canary run was executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
