using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BatchUpdateExclusionWindowsError
{
    /// <summary>
    /// The SLO ID in the error.
    /// </summary>
    [JsonPropertyName("SloId")]
    public required string SloId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error code.
    /// </summary>
    [JsonPropertyName("ErrorCode")]
    public required string ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message.
    /// </summary>
    [JsonPropertyName("ErrorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
