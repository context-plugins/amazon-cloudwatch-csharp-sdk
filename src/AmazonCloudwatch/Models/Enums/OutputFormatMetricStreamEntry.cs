using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The output format of this metric stream. Valid values are json, opentelemetry1.0, and opentelemetry0.7.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormatMetricStreamEntry>))]
public sealed class OutputFormatMetricStreamEntry : OpenStringEnum<OutputFormatMetricStreamEntry>
{
    private OutputFormatMetricStreamEntry(string value) : base(value)
    {
    }

    public static readonly OutputFormatMetricStreamEntry Json = new("json");

    public static readonly OutputFormatMetricStreamEntry Opentelemetry07 = new("opentelemetry0.7");

    public static readonly OutputFormatMetricStreamEntry Opentelemetry10 = new("opentelemetry1.0");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onOpentelemetry07,
        Func<TResult> onOpentelemetry10,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Opentelemetry07 => onOpentelemetry07(),
            _ when this == Opentelemetry10 => onOpentelemetry10(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onOpentelemetry07, Action onOpentelemetry10, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Opentelemetry07) onOpentelemetry07();
        else if (this == Opentelemetry10) onOpentelemetry10();
        else otherwise(Value);
    }
}
