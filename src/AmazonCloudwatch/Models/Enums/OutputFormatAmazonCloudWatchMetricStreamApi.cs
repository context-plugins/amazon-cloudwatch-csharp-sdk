using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The output format for the stream. Valid values are json, opentelemetry1.0, and opentelemetry0.7. For more information about metric stream output formats, see Metric streams output formats.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputFormatAmazonCloudWatchMetricStreamApi>))]
public sealed class OutputFormatAmazonCloudWatchMetricStreamApi : OpenStringEnum<OutputFormatAmazonCloudWatchMetricStreamApi>
{
    private OutputFormatAmazonCloudWatchMetricStreamApi(string value) : base(value)
    {
    }

    public static readonly OutputFormatAmazonCloudWatchMetricStreamApi Json = new("json");

    public static readonly OutputFormatAmazonCloudWatchMetricStreamApi Opentelemetry07 = new("opentelemetry0.7");

    public static readonly OutputFormatAmazonCloudWatchMetricStreamApi Opentelemetry10 = new("opentelemetry1.0");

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
