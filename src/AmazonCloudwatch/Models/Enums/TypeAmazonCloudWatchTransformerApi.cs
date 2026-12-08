using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type to convert the field value to. Valid values are integer, double, string and boolean.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonCloudWatchTransformerApi>))]
public sealed class TypeAmazonCloudWatchTransformerApi : OpenStringEnum<TypeAmazonCloudWatchTransformerApi>
{
    private TypeAmazonCloudWatchTransformerApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonCloudWatchTransformerApi Boolean = new("boolean");

    public static readonly TypeAmazonCloudWatchTransformerApi Integer = new("integer");

    public static readonly TypeAmazonCloudWatchTransformerApi Double = new("double");

    public static readonly TypeAmazonCloudWatchTransformerApi String = new("string");

    public TResult Match<TResult>(Func<TResult> onBoolean,
        Func<TResult> onInteger,
        Func<TResult> onDouble,
        Func<TResult> onString,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Boolean => onBoolean(),
            _ when this == Integer => onInteger(),
            _ when this == Double => onDouble(),
            _ when this == String => onString(),
            _ => otherwise(Value)
        };

    public void Match(Action onBoolean, Action onInteger, Action onDouble, Action onString, Action<string> otherwise)
    {
        if (this == Boolean) onBoolean();
        else if (this == Integer) onInteger();
        else if (this == Double) onDouble();
        else if (this == String) onString();
        else otherwise(Value);
    }
}
