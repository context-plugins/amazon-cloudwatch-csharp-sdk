using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record StopQueryRequest
{
    /// <summary>
    /// The ID number of the query to stop. To find this ID number, use DescribeQueries.
    /// </summary>
    [JsonPropertyName("queryId")]
    public required string QueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
