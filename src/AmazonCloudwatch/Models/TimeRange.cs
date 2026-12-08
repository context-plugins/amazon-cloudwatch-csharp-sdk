using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record TimeRange
{
    /// <summary>
    /// The beginning of the time range to retrieve performance events from.
    /// </summary>
    [JsonPropertyName("After")]
    public required int After { get; init; }

    /// <summary>
    /// The end of the time range to retrieve performance events from. If you omit this, the time range extends to the time that this operation is performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Before")]
    public int? Before { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
