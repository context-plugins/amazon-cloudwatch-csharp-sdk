using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetLogFieldsRequest
{
    /// <summary>
    /// The name of the data source to retrieve log fields for.
    /// </summary>
    [JsonPropertyName("dataSourceName")]
    public required string DataSourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the data source to retrieve log fields for.
    /// </summary>
    [JsonPropertyName("dataSourceType")]
    public required string DataSourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
