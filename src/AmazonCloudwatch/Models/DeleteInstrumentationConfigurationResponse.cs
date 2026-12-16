using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteInstrumentationConfigurationResponse
{
    /// <summary>
    /// The result of the delete request. The value is DELETED when the configuration has been removed.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DeletionStatus")]
    public string DeletionStatus { get; private init; } = "DELETED";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
