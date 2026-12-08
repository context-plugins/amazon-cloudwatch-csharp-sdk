using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Observation
{
    /// <summary>
    /// The ID of the observation type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The time when the observation was first detected, in epoch seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the observation ended, in epoch seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The source type of the observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public string? SourceType { get; init; }

    /// <summary>
    /// The source resource ARN of the observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceARN")]
    public string? SourceArn { get; init; }

    /// <summary>
    /// The log group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroup")]
    public string? LogGroup { get; init; }

    /// <summary>
    /// The timestamp in the CloudWatch Logs that specifies when the matched line occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineTime")]
    public DateTimeOffset? LineTime { get; init; }

    /// <summary>
    /// The log text of the observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogText")]
    public string? LogText { get; init; }

    /// <summary>
    /// The log filter of the observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFilter")]
    public LogFilter? LogFilter { get; init; }

    /// <summary>
    /// The namespace of the observation metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricNamespace")]
    public string? MetricNamespace { get; init; }

    /// <summary>
    /// The name of the observation metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricName")]
    public string? MetricName { get; init; }

    /// <summary>
    /// The unit of the source observation metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// The value of the source observation metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public double? Value { get; init; }

    /// <summary>
    /// The ID of the CloudWatch Event-based observation related to the detected problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchEventId")]
    public string? CloudWatchEventId { get; init; }

    /// <summary>
    /// The source of the CloudWatch Event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchEventSource")]
    public CloudWatchEventSource? CloudWatchEventSource { get; init; }

    /// <summary>
    /// The detail type of the CloudWatch Event-based observation, for example, EC2 Instance State-change Notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchEventDetailType")]
    public string? CloudWatchEventDetailType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Health Event-based observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventArn")]
    public string? HealthEventArn { get; init; }

    /// <summary>
    /// The service to which the Health Event belongs, such as EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthService")]
    public string? HealthService { get; init; }

    /// <summary>
    /// The type of the Health event, for example, AWS_EC2_POWER_CONNECTIVITY_ISSUE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventTypeCode")]
    public string? HealthEventTypeCode { get; init; }

    /// <summary>
    /// The category of the Health event, such as issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventTypeCategory")]
    public string? HealthEventTypeCategory { get; init; }

    /// <summary>
    /// The description of the Health event provided by the service, such as Amazon EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventDescription")]
    public string? HealthEventDescription { get; init; }

    /// <summary>
    /// The deployment ID of the CodeDeploy-based observation related to the detected problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeployDeploymentId")]
    public string? CodeDeployDeploymentId { get; init; }

    /// <summary>
    /// The deployment group to which the CodeDeploy deployment belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeployDeploymentGroup")]
    public string? CodeDeployDeploymentGroup { get; init; }

    /// <summary>
    /// The status of the CodeDeploy deployment, for example SUCCESS or FAILURE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeployState")]
    public string? CodeDeployState { get; init; }

    /// <summary>
    /// The CodeDeploy application to which the deployment belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeployApplication")]
    public string? CodeDeployApplication { get; init; }

    /// <summary>
    /// The instance group to which the CodeDeploy instance belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeployInstanceGroupId")]
    public string? CodeDeployInstanceGroupId { get; init; }

    /// <summary>
    /// The state of the instance, such as STOPPING or TERMINATING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2State")]
    public string? Ec2State { get; init; }

    /// <summary>
    /// The category of an RDS event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsEventCategories")]
    public string? RdsEventCategories { get; init; }

    /// <summary>
    /// The message of an RDS event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsEventMessage")]
    public string? RdsEventMessage { get; init; }

    /// <summary>
    /// The name of the S3 CloudWatch Event-based observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3EventName")]
    public string? S3EventName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the step function execution-based observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatesExecutionArn")]
    public string? StatesExecutionArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the step function-based observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatesArn")]
    public string? StatesArn { get; init; }

    /// <summary>
    /// The status of the step function-related observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatesStatus")]
    public string? StatesStatus { get; init; }

    /// <summary>
    /// The input to the step function-based observation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatesInput")]
    public string? StatesInput { get; init; }

    /// <summary>
    /// The type of EBS CloudWatch event, such as createVolume, deleteVolume or attachVolume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsEvent")]
    public string? EbsEvent { get; init; }

    /// <summary>
    /// The result of an EBS CloudWatch event, such as failed or succeeded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsResult")]
    public string? EbsResult { get; init; }

    /// <summary>
    /// The cause of an EBS CloudWatch event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsCause")]
    public string? EbsCause { get; init; }

    /// <summary>
    /// The request ID of an EBS CloudWatch event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsRequestId")]
    public string? EbsRequestId { get; init; }

    /// <summary>
    /// The X-Ray request fault percentage for this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayFaultPercent")]
    public int? XRayFaultPercent { get; init; }

    /// <summary>
    /// The X-Ray request throttle percentage for this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayThrottlePercent")]
    public int? XRayThrottlePercent { get; init; }

    /// <summary>
    /// The X-Ray request error percentage for this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayErrorPercent")]
    public int? XRayErrorPercent { get; init; }

    /// <summary>
    /// The X-Ray request count for this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayRequestCount")]
    public int? XRayRequestCount { get; init; }

    /// <summary>
    /// The X-Ray node request average latency for this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayRequestAverageLatency")]
    public int? XRayRequestAverageLatency { get; init; }

    /// <summary>
    /// The name of the X-Ray node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayNodeName")]
    public string? XRayNodeName { get; init; }

    /// <summary>
    /// The type of the X-Ray node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XRayNodeType")]
    public string? XRayNodeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
