using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record RecurrenceRule
{
    /// <summary>
    /// A cron or rate expression that specifies the schedule for the exclusion window.
    /// </summary>
    [JsonPropertyName("Expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
