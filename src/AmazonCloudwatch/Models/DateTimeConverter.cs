using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DateTimeConverter
{
    /// <summary>
    /// The key to apply the date conversion to.
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON field to store the result in.
    /// </summary>
    [JsonPropertyName("target")]
    public required string Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The datetime format to use for the converted data in the target field. If you omit this, the default of yyyy-MM-dd'T'HH:mm:ss.SSS'Z is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFormat")]
    public string? TargetFormat { get; init; }

    /// <summary>
    /// A list of patterns to match against the source field.
    /// </summary>
    [JsonPropertyName("matchPatterns")]
    public required IReadOnlyList<string> MatchPatterns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time zone of the source field. If you omit this, the default used is the UTC zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceTimezone")]
    public string? SourceTimezone { get; init; }

    /// <summary>
    /// The time zone of the target field. If you omit this, the default used is the UTC zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTimezone")]
    public string? TargetTimezone { get; init; }

    /// <summary>
    /// The locale of the source field. If you omit this, the default of locale.ROOT is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public string? Locale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DateTimeConverter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && Target.ValueEquals(other.Target)
            && TargetFormat.ValueEquals(other.TargetFormat)
            && MatchPatterns.ValueEquals(other.MatchPatterns)
            && SourceTimezone.ValueEquals(other.SourceTimezone)
            && TargetTimezone.ValueEquals(other.TargetTimezone)
            && Locale.ValueEquals(other.Locale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(Target);
        hash.AddValue(TargetFormat);
        hash.AddValue(MatchPatterns);
        hash.AddValue(SourceTimezone);
        hash.AddValue(TargetTimezone);
        hash.AddValue(Locale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
