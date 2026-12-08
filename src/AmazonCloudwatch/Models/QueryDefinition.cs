using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record QueryDefinition
{
    /// <summary>
    /// The query language used for this query. For more information about the query languages that CloudWatch Logs supports, see Supported query languages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryLanguage")]
    public QueryLanguage? QueryLanguage { get; init; }

    /// <summary>
    /// The unique ID of the query definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryDefinitionId")]
    public string? QueryDefinitionId { get; init; }

    /// <summary>
    /// The name of the query definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The query string to use for this definition. For more information, see CloudWatch Logs Insights Query Syntax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    /// <summary>
    /// The date that the query definition was most recently modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModified")]
    public int? LastModified { get; init; }

    /// <summary>
    /// If this query definition contains a list of log groups that it is limited to, that list appears here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroupNames")]
    public IReadOnlyList<string>? LogGroupNames { get; init; }

    /// <summary>
    /// If this query definition contains a list of query parameters that define placeholder variables for the query string, that list appears here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyList<QueryParameter>? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryLanguage.ValueEquals(other.QueryLanguage)
            && QueryDefinitionId.ValueEquals(other.QueryDefinitionId)
            && Name.ValueEquals(other.Name)
            && QueryString.ValueEquals(other.QueryString)
            && LastModified.ValueEquals(other.LastModified)
            && LogGroupNames.ValueEquals(other.LogGroupNames)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryLanguage);
        hash.AddValue(QueryDefinitionId);
        hash.AddValue(Name);
        hash.AddValue(QueryString);
        hash.AddValue(LastModified);
        hash.AddValue(LogGroupNames);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
