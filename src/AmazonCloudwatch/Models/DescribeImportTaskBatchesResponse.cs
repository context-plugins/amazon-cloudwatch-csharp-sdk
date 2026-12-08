using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DescribeImportTaskBatchesResponse
{
    /// <summary>
    /// The ARN of the source being imported from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importSourceArn")]
    public string? ImportSourceArn { get; init; }

    /// <summary>
    /// The ID of the import task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importId")]
    public string? ImportId { get; init; }

    /// <summary>
    /// The list of import batches that match the request filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importBatches")]
    public IReadOnlyList<ImportBatch>? ImportBatches { get; init; }

    /// <summary>
    /// The token to use when requesting the next set of results. Not present if there are no additional results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeImportTaskBatchesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImportSourceArn.ValueEquals(other.ImportSourceArn)
            && ImportId.ValueEquals(other.ImportId)
            && ImportBatches.ValueEquals(other.ImportBatches)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImportSourceArn);
        hash.AddValue(ImportId);
        hash.AddValue(ImportBatches);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
