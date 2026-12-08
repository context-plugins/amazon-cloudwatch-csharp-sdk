using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AuditFinding
{
    /// <summary>
    /// The key attributes that identify the service or entity this audit finding relates to. This is a string-to-string map that includes fields like Type, Name, and Environment.
    /// </summary>
    [JsonPropertyName("KeyAttributes")]
    public required IReadOnlyDictionary<string, string> KeyAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// An array of auditor results that contain the specific findings, descriptions, and severity levels identified by different auditing algorithms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuditorResults")]
    public IReadOnlyList<AuditorResult>? AuditorResults { get; init; }

    /// <summary>
    /// The name of the operation associated with this audit finding, if the finding is specific to a particular service operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operation")]
    public string? Operation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricGraph")]
    public MetricGraph? MetricGraph { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependencyGraph")]
    public DependencyGraph? DependencyGraph { get; init; }

    /// <summary>
    /// The type of audit finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && AuditorResults.ValueEquals(other.AuditorResults)
            && Operation.ValueEquals(other.Operation)
            && MetricGraph.ValueEquals(other.MetricGraph)
            && DependencyGraph.ValueEquals(other.DependencyGraph)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyAttributes);
        hash.AddValue(AuditorResults);
        hash.AddValue(Operation);
        hash.AddValue(MetricGraph);
        hash.AddValue(DependencyGraph);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
