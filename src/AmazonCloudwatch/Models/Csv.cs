using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record Csv
{
    /// <summary>
    /// The character used used as a text qualifier for a single column of data. If you omit this, the double quotation mark " character is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quoteCharacter")]
    public string? QuoteCharacter { get; init; }

    /// <summary>
    /// The character used to separate each column in the original comma-separated value log event. If you omit this, the processor looks for the comma , character as the delimiter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delimiter")]
    public string? Delimiter { get; init; }

    /// <summary>
    /// An array of names to use for the columns in the transformed log event. If you omit this, default column names ([column_1, column_2 ...]) are used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columns")]
    public IReadOnlyList<string>? Columns { get; init; }

    /// <summary>
    /// The path to the field in the log event that has the comma separated values to be parsed. If you omit this value, the whole log message is processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The path to the parent field to put transformed key value pairs under. If you omit this value, the key value pairs will be placed under the root node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Csv? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QuoteCharacter.ValueEquals(other.QuoteCharacter)
            && Delimiter.ValueEquals(other.Delimiter)
            && Columns.ValueEquals(other.Columns)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QuoteCharacter);
        hash.AddValue(Delimiter);
        hash.AddValue(Columns);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
