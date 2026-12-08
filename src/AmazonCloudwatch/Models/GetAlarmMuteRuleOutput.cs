using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetAlarmMuteRuleOutput
{
    /// <summary>
    /// The name of the alarm mute rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the alarm mute rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlarmMuteRuleArn")]
    public string? AlarmMuteRuleArn { get; init; }

    /// <summary>
    /// The description of the alarm mute rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rule")]
    public Rule? Rule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MuteTargets")]
    public MuteTargets? MuteTargets { get; init; }

    /// <summary>
    /// The date and time when the mute rule becomes active. If not set, the rule is active immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date and time when the mute rule expires and is no longer evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpireDate")]
    public DateTimeOffset? ExpireDate { get; init; }

    /// <summary>
    /// The current status of the alarm mute rule. Valid values are SCHEDULED, ACTIVE, or EXPIRED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The date and time when the mute rule was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTimestamp")]
    public DateTimeOffset? LastUpdatedTimestamp { get; init; }

    /// <summary>
    /// Indicates whether the mute rule is one-time or recurring. Valid values are ONE_TIME or RECURRING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MuteType")]
    public string? MuteType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
