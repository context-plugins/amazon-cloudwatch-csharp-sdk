using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record AuditorResult
{
    /// <summary>
    /// The name of the auditor algorithm that generated this result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Auditor")]
    public string? Auditor { get; init; }

    /// <summary>
    /// A detailed description of the audit finding, explaining what was observed and potential implications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// This is a string-to-string map. It contains additional data about the result of an automated audit analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Data")]
    public IReadOnlyDictionary<string, string>? Data
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The severity level of this audit finding, indicating the importance and potential impact of the issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public Severity? Severity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditorResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Auditor.ValueEquals(other.Auditor)
            && Description.ValueEquals(other.Description)
            && Data.ValueEquals(other.Data)
            && Severity.ValueEquals(other.Severity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Auditor);
        hash.AddValue(Description);
        hash.AddValue(Data);
        hash.AddValue(Severity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
