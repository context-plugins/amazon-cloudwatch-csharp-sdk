using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CreateApplicationRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceGroupName")]
    public string? ResourceGroupName { get; init; }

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
    /// The SNS notification topic ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SNSNotificationArn")]
    public string? SnsNotificationArn { get; init; }

    /// <summary>
    /// List of tags to add to the application. tag key (Key) and an associated tag value (Value). The maximum length of a tag key is 128 characters. The maximum length of a tag value is 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<ApplicationinsightsTag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether Application Insights automatically configures unmonitored resources in the resource group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoConfigEnabled")]
    public bool? AutoConfigEnabled { get; init; }

    /// <summary>
    /// Configures all of the resources in the resource group by applying the recommended configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoCreate")]
    public bool? AutoCreate { get; init; }

    /// <summary>
    /// Application Insights can create applications based on a resource group or on an account. To create an account-based application using all of the resources in the account, set this parameter to ACCOUNT_BASED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupingType")]
    public GroupingType? GroupingType { get; init; }

    /// <summary>
    /// If set to true, the managed policies for SSM and CW will be attached to the instance roles if they are missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachMissingPermission")]
    public bool? AttachMissingPermission { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateApplicationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceGroupName.ValueEquals(other.ResourceGroupName)
            && OpsCenterEnabled.ValueEquals(other.OpsCenterEnabled)
            && CweMonitorEnabled.ValueEquals(other.CweMonitorEnabled)
            && OpsItemSnsTopicArn.ValueEquals(other.OpsItemSnsTopicArn)
            && SnsNotificationArn.ValueEquals(other.SnsNotificationArn)
            && Tags.ValueEquals(other.Tags)
            && AutoConfigEnabled.ValueEquals(other.AutoConfigEnabled)
            && AutoCreate.ValueEquals(other.AutoCreate)
            && GroupingType.ValueEquals(other.GroupingType)
            && AttachMissingPermission.ValueEquals(other.AttachMissingPermission)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceGroupName);
        hash.AddValue(OpsCenterEnabled);
        hash.AddValue(CweMonitorEnabled);
        hash.AddValue(OpsItemSnsTopicArn);
        hash.AddValue(SnsNotificationArn);
        hash.AddValue(Tags);
        hash.AddValue(AutoConfigEnabled);
        hash.AddValue(AutoCreate);
        hash.AddValue(GroupingType);
        hash.AddValue(AttachMissingPermission);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
