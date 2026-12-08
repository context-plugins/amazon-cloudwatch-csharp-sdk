using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ParseKeyValue
{
    /// <summary>
    /// Path to the field in the log event that will be parsed. Use dot notation to access child fields. For example, store.book
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The destination field to put the extracted key-value pairs into
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// The field delimiter string that is used between key-value pairs in the original log events. If you omit this, the ampersand &amp; character is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDelimiter")]
    public string? FieldDelimiter { get; init; }

    /// <summary>
    /// The delimiter string to use between the key and value in each pair in the transformed log event. If you omit this, the equal = character is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyValueDelimiter")]
    public string? KeyValueDelimiter { get; init; }

    /// <summary>
    /// If you want to add a prefix to all transformed keys, specify it here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPrefix")]
    public string? KeyPrefix { get; init; }

    /// <summary>
    /// A value to insert into the value field in the result, when a key-value pair is not successfully split.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonMatchValue")]
    public string? NonMatchValue { get; init; }

    /// <summary>
    /// Specifies whether to overwrite the value if the destination key already exists. If you omit this, the default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overwriteIfExists")]
    public bool? OverwriteIfExists { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
