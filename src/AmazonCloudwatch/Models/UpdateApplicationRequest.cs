using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record UpdateApplicationRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonPropertyName("ResourceGroupName")]
    public required string ResourceGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When set to true, creates opsItems for any problems detected on an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpsCenterEnabled")]
    public bool? OpsCenterEnabled { get; init; }

    /// <summary>
    /// Indicates whether Application Insights can listen to CloudWatch events for the application resources, such as instance terminated, failed deployment, and others.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CWEMonitorEnabled")]
    public bool? CweMonitorEnabled { get; init; }

    /// <summary>
    /// The SNS topic provided to Application Insights that is associated to the created opsItem. Allows you to receive notifications for updates to the opsItem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpsItemSNSTopicArn")]
    public string? OpsItemSnsTopicArn { get; init; }

    /// <summary>
    /// The SNS topic ARN. Allows you to receive SNS notifications for updates and issues with an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SNSNotificationArn")]
    public string? SnsNotificationArn { get; init; }

    /// <summary>
    /// Disassociates the SNS topic from the opsItem created for detected problems.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSNSTopic")]
    public bool? RemoveSnsTopic { get; init; }

    /// <summary>
    /// Turns auto-configuration on or off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoConfigEnabled")]
    public bool? AutoConfigEnabled { get; init; }

    /// <summary>
    /// If set to true, the managed policies for SSM and CW will be attached to the instance roles if they are missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachMissingPermission")]
    public bool? AttachMissingPermission { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
