using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ApplicationInfo
{
    /// <summary>
    /// The Amazon Web Services account ID for the owner of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The name of the resource group used for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceGroupName")]
    public string? ResourceGroupName { get; init; }

    /// <summary>
    /// The lifecycle of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LifeCycle")]
    public string? LifeCycle { get; init; }

    /// <summary>
    /// The SNS topic provided to Application Insights that is associated to the created opsItems to receive SNS notifications for opsItem updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpsItemSNSTopicArn")]
    public string? OpsItemSnsTopicArn { get; init; }

    /// <summary>
    /// The SNS topic ARN that is associated with SNS notifications for updates or issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SNSNotificationArn")]
    public string? SnsNotificationArn { get; init; }

    /// <summary>
    /// Indicates whether Application Insights will create opsItems for any problem detected by Application Insights for an application.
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
    /// The issues on the user side that block Application Insights from successfully monitoring an application. Example remarks include: “Configuring application, detected 1 Errors, 3 Warnings” “Configuring application, detected 1 Unconfigured Components”
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remarks")]
    public string? Remarks { get; init; }

    /// <summary>
    /// Indicates whether auto-configuration is turned on for this application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoConfigEnabled")]
    public bool? AutoConfigEnabled { get; init; }

    /// <summary>
    /// The method used by Application Insights to onboard your resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscoveryType")]
    public DiscoveryType? DiscoveryType { get; init; }

    /// <summary>
    /// If set to true, the managed policies for SSM and CW will be attached to the instance roles if they are missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachMissingPermission")]
    public bool? AttachMissingPermission { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
