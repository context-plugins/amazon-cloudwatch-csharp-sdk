using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ListAttachedLinksItem
{
    /// <summary>
    /// The label that was assigned to this link at creation, with the variables resolved to their actual values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Label")]
    public string? Label { get; init; }

    /// <summary>
    /// The ARN of the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkArn")]
    public string? LinkArn { get; init; }

    /// <summary>
    /// The resource types supported by this link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAttachedLinksItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Label.ValueEquals(other.Label)
            && LinkArn.ValueEquals(other.LinkArn)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Label);
        hash.AddValue(LinkArn);
        hash.AddValue(ResourceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
