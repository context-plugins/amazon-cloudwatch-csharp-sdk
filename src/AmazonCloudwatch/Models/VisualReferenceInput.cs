using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record VisualReferenceInput
{
    /// <summary>
    /// An array of screenshots that will be used as the baseline for visual monitoring in future runs of this canary. If there is a screenshot that you don't want to be used for visual monitoring, remove it from this array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseScreenshots")]
    public IReadOnlyList<BaseScreenshot>? BaseScreenshots { get; init; }

    /// <summary>
    /// Specifies which canary run to use the screenshots from as the baseline for future visual monitoring with this canary. Valid values are nextrun to use the screenshots from the next run after this update is made, lastrun to use the screenshots from the most recent run before this update was made, or the value of Id in the CanaryRun from a run of this a canary in the past 31 days. If you specify the Id of a canary run older than 31 days, the operation returns a 400 validation exception error..
    /// </summary>
    [JsonPropertyName("BaseCanaryRunId")]
    public required string BaseCanaryRunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The browser type associated with this visual reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BrowserType")]
    public BrowserTypeVariantIstchr? BrowserType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VisualReferenceInput? other)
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
