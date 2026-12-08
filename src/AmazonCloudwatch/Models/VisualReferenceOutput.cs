using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record VisualReferenceOutput
{
    /// <summary>
    /// An array of screenshots that are used as the baseline for comparisons during visual monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseScreenshots")]
    public IReadOnlyList<BaseScreenshot>? BaseScreenshots { get; init; }

    /// <summary>
    /// The ID of the canary run that produced the baseline screenshots that are used for visual monitoring comparisons by this canary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseCanaryRunId")]
    public string? BaseCanaryRunId { get; init; }

    /// <summary>
    /// The browser type associated with this visual reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserType")]
    public BrowserTypeVariantIstchr? BrowserType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VisualReferenceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaseScreenshots.ValueEquals(other.BaseScreenshots)
            && BaseCanaryRunId.ValueEquals(other.BaseCanaryRunId)
            && BrowserType.ValueEquals(other.BrowserType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaseScreenshots);
        hash.AddValue(BaseCanaryRunId);
        hash.AddValue(BrowserType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
