using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The format of the logs that are sent to this delivery destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormat>))]
public sealed class OutputFormat : OpenStringEnum<OutputFormat>
{
    private OutputFormat(string value) : base(value)
    {
    }

    public static readonly OutputFormat Json = new("json");

    public static readonly OutputFormat Plain = new("plain");

    public static readonly OutputFormat W3C = new("w3c");

    public static readonly OutputFormat Raw = new("raw");

    public static readonly OutputFormat Parquet = new("parquet");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onPlain,
        Func<TResult> onW3C,
        Func<TResult> onRaw,
        Func<TResult> onParquet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Plain => onPlain(),
            _ when this == W3C => onW3C(),
            _ when this == Raw => onRaw(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson,
        Action onPlain,
        Action onW3C,
        Action onRaw,
        Action onParquet,
        Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Plain) onPlain();
        else if (this == W3C) onW3C();
        else if (this == Raw) onRaw();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
