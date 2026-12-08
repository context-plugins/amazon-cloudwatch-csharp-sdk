using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ParseToOcsf
{
    /// <summary>
    /// The path to the field in the log event that you want to parse. If you omit this value, the whole log message is parsed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// Specify the service or process that produces the log events that will be converted with this processor.
    /// </summary>
    [JsonPropertyName("eventSource")]
    public required EventSource EventSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify which version of the OCSF schema to use for the transformed log events.
    /// </summary>
    [JsonPropertyName("ocsfVersion")]
    public required OcsfVersion OcsfVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the OCSF mapping to use for parsing log data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappingVersion")]
    public string? MappingVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
