using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record SetAlarmStateInput
{
    /// <summary>
    /// The name of the alarm.
    /// </summary>
    [JsonPropertyName("AlarmName")]
    public required string AlarmName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the state.
    /// </summary>
    [JsonPropertyName("StateValue")]
    public required StateValueAmazonCloudWatchAmazonCloudwatchApiApi StateValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason that this alarm is set to this specific state, in text format.
    /// </summary>
    [JsonPropertyName("StateReason")]
    public required string StateReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason that this alarm is set to this specific state, in JSON format. For SNS or EC2 alarm actions, this is just informational. But for EC2 Auto Scaling or application Auto Scaling alarm actions, the Auto Scaling policy uses the information in this field to take the correct action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReasonData")]
    public string? StateReasonData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
