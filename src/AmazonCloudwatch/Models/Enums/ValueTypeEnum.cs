using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The data type of the configuration value. Valid values are string, boolean, int, double, and long.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueTypeEnum>))]
public sealed class ValueTypeEnum : OpenStringEnum<ValueTypeEnum>
{
    private ValueTypeEnum(string value) : base(value)
    {
    }

    public static readonly ValueTypeEnum String = new("string");

    public static readonly ValueTypeEnum Boolean = new("boolean");

    public static readonly ValueTypeEnum Int = new("int");

    public static readonly ValueTypeEnum Double = new("double");

    public static readonly ValueTypeEnum Long = new("long");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onBoolean,
        Func<TResult> onInt,
        Func<TResult> onDouble,
        Func<TResult> onLong,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Boolean => onBoolean(),
            _ when this == Int => onInt(),
            _ when this == Double => onDouble(),
            _ when this == Long => onLong(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onBoolean,
        Action onInt,
        Action onDouble,
        Action onLong,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Boolean) onBoolean();
        else if (this == Int) onInt();
        else if (this == Double) onDouble();
        else if (this == Long) onLong();
        else otherwise(Value);
    }
}
