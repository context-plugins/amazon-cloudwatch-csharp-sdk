using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteAlarmMuteRuleInput
{
    /// <summary>
    /// The name of the alarm mute rule to delete.
    /// </summary>
    [JsonPropertyName("AlarmMuteRuleName")]
    public required string AlarmMuteRuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
