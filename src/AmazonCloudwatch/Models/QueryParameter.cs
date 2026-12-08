using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record QueryParameter
{
    /// <summary>
    /// The name of the query parameter. A query parameter name must start with a letter or underscore, and contain only letters, digits, and underscores.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default value to use for this query parameter if no value is supplied at execution time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// A description of the query parameter that explains its purpose or expected values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
