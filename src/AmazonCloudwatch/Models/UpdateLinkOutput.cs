using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record UpdateLinkOutput
{
    /// <summary>
    /// The ARN of the link that you have updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The random ID string that Amazon Web Services generated as part of the sink ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The label assigned to this link, with the variables resolved to their actual values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Label")]
    public string? Label { get; init; }

    /// <summary>
    /// The exact label template that was specified when the link was created, with the template variables not resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LabelTemplate")]
    public string? LabelTemplate { get; init; }

    /// <summary>
    /// The resource types now supported by this link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    /// <summary>
    /// The ARN of the sink that is used for this link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SinkArn")]
    public string? SinkArn { get; init; }

    /// <summary>
    /// The tags assigned to the link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LinkConfiguration")]
    public LinkConfiguration? LinkConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateLinkOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Label.ValueEquals(other.Label)
            && LabelTemplate.ValueEquals(other.LabelTemplate)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && SinkArn.ValueEquals(other.SinkArn)
            && Tags.ValueEquals(other.Tags)
            && LinkConfiguration.ValueEquals(other.LinkConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Label);
        hash.AddValue(LabelTemplate);
        hash.AddValue(ResourceTypes);
        hash.AddValue(SinkArn);
        hash.AddValue(Tags);
        hash.AddValue(LinkConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
