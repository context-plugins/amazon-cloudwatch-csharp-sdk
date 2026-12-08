using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PatternToken
{
    /// <summary>
    /// For a dynamic token, this indicates where in the pattern that this token appears, related to other dynamic tokens. The dynamic token that appears first has a value of 1, the one that appears second is 2, and so on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicTokenPosition")]
    public int? DynamicTokenPosition { get; init; }

    /// <summary>
    /// Specifies whether this is a dynamic token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDynamic")]
    public bool? IsDynamic { get; init; }

    /// <summary>
    /// The string represented by this token. If this is a dynamic token, the value will be
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenString")]
    public string? TokenString { get; init; }

    /// <summary>
    /// Contains the values found for a dynamic token, and the number of times each value was found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enumerations")]
    public IReadOnlyDictionary<string, int>? Enumerations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A name that CloudWatch Logs assigned to this dynamic token to make the pattern more readable. The string part of the inferredTokenName gives you a clearer idea of the content of this token. The number part of the inferredTokenName shows where in the pattern this token appears, compared to other dynamic tokens. CloudWatch Logs assigns the string part of the name based on analyzing the content of the log events that contain it. For example, an inferred token name of IPAddress-3 means that the token represents an IP address, and this token is the third dynamic token in the pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredTokenName")]
    public string? InferredTokenName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PatternToken? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DynamicTokenPosition.ValueEquals(other.DynamicTokenPosition)
            && IsDynamic.ValueEquals(other.IsDynamic)
            && TokenString.ValueEquals(other.TokenString)
            && Enumerations.ValueEquals(other.Enumerations)
            && InferredTokenName.ValueEquals(other.InferredTokenName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DynamicTokenPosition);
        hash.AddValue(IsDynamic);
        hash.AddValue(TokenString);
        hash.AddValue(Enumerations);
        hash.AddValue(InferredTokenName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
