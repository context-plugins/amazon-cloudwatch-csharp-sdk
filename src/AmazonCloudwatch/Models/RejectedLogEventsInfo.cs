using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record RejectedLogEventsInfo
{
    /// <summary>
    /// The index of the first log event that is too new. This field is inclusive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tooNewLogEventStartIndex")]
    public int? TooNewLogEventStartIndex { get; init; }

    /// <summary>
    /// The index of the last log event that is too old. This field is exclusive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tooOldLogEventEndIndex")]
    public int? TooOldLogEventEndIndex { get; init; }

    /// <summary>
    /// The expired log events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiredLogEventEndIndex")]
    public int? ExpiredLogEventEndIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
