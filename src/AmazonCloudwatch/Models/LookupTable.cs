using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record LookupTable
{
    /// <summary>
    /// The ARN of the lookup table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupTableArn")]
    public string? LookupTableArn { get; init; }

    /// <summary>
    /// The name of the lookup table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupTableName")]
    public string? LookupTableName { get; init; }

    /// <summary>
    /// The description of the lookup table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The column headers from the first row of the CSV file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableFields")]
    public IReadOnlyList<string>? TableFields { get; init; }

    /// <summary>
    /// The number of data rows in the lookup table, excluding the header row.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsCount")]
    public int? RecordsCount { get; init; }

    /// <summary>
    /// The size of the lookup table in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sizeBytes")]
    public int? SizeBytes { get; init; }

    /// <summary>
    /// The time when the lookup table was last updated, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public int? LastUpdatedTime { get; init; }

    /// <summary>
    /// The ARN of the KMS key used to encrypt the lookup table data, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LookupTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LookupTableArn.ValueEquals(other.LookupTableArn)
            && LookupTableName.ValueEquals(other.LookupTableName)
            && Description.ValueEquals(other.Description)
            && TableFields.ValueEquals(other.TableFields)
            && RecordsCount.ValueEquals(other.RecordsCount)
            && SizeBytes.ValueEquals(other.SizeBytes)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LookupTableArn);
        hash.AddValue(LookupTableName);
        hash.AddValue(Description);
        hash.AddValue(TableFields);
        hash.AddValue(RecordsCount);
        hash.AddValue(SizeBytes);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(KmsKeyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
