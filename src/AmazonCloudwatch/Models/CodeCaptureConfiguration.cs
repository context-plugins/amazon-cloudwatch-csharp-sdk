using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CodeCaptureConfiguration
{
    /// <summary>
    /// The function arguments to capture. Omit to capture defaults, use an empty list to capture none, use ["*"] to capture all arguments, or specify argument names to capture selectively (up to 10 entries).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptureArguments")]
    public IReadOnlyList<string>? CaptureArguments { get; init; }

    /// <summary>
    /// Whether to capture the return value. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptureReturn")]
    public bool? CaptureReturn { get; init; }

    /// <summary>
    /// Whether to capture a stack trace when the instrumentation point is hit. Defaults to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptureStackTrace")]
    public bool? CaptureStackTrace { get; init; }

    /// <summary>
    /// The local variables to capture by name. Omit or pass an empty list to capture none. You can specify up to 20 names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptureLocals")]
    public IReadOnlyList<string>? CaptureLocals { get; init; }

    [JsonPropertyName("CaptureLimits")]
    public required CaptureLimitsConfig CaptureLimits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeCaptureConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaptureArguments.ValueEquals(other.CaptureArguments)
            && CaptureReturn.ValueEquals(other.CaptureReturn)
            && CaptureStackTrace.ValueEquals(other.CaptureStackTrace)
            && CaptureLocals.ValueEquals(other.CaptureLocals)
            && CaptureLimits.ValueEquals(other.CaptureLimits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaptureArguments);
        hash.AddValue(CaptureReturn);
        hash.AddValue(CaptureStackTrace);
        hash.AddValue(CaptureLocals);
        hash.AddValue(CaptureLimits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
