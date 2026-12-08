using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DeliverySourceConfigurationSchema
{
    /// <summary>
    /// The name of the configuration.
    /// </summary>
    [JsonPropertyName("keyName")]
    public required string KeyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the configuration value. Valid values are string, boolean, int, double, and long.
    /// </summary>
    [JsonPropertyName("valueType")]
    public required ValueTypeEnum ValueType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default value of the configuration that is used when a value is not specified in a PutDeliverySource request.
    /// </summary>
    [JsonPropertyName("defaultValue")]
    public required string DefaultValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of allowed values for the configuration. Empty for free-form configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedValues")]
    public IReadOnlyList<string>? SupportedValues { get; init; }

    /// <summary>
    /// The minimum numeric value allowed for the configuration. This applies only when the valueType is a numeric type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minValue")]
    public double? MinValue { get; init; }

    /// <summary>
    /// The maximum numeric value allowed for the configuration. This applies only when the valueType is a numeric type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxValue")]
    public double? MaxValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeliverySourceConfigurationSchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyName.ValueEquals(other.KeyName)
            && ValueType.ValueEquals(other.ValueType)
            && DefaultValue.ValueEquals(other.DefaultValue)
            && SupportedValues.ValueEquals(other.SupportedValues)
            && MinValue.ValueEquals(other.MinValue)
            && MaxValue.ValueEquals(other.MaxValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyName);
        hash.AddValue(ValueType);
        hash.AddValue(DefaultValue);
        hash.AddValue(SupportedValues);
        hash.AddValue(MinValue);
        hash.AddValue(MaxValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
