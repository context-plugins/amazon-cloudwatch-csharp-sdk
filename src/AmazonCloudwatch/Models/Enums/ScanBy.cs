using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specified whether to return the newest or oldest alarm history first. Specify TimestampDescending to have the newest event history returned first, and specify TimestampAscending to have the oldest history returned first.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanBy>))]
public sealed class ScanBy : OpenStringEnum<ScanBy>
{
    private ScanBy(string value) : base(value)
    {
    }

    public static readonly ScanBy TimestampDescending = new("TimestampDescending");

    public static readonly ScanBy TimestampAscending = new("TimestampAscending");

    public TResult Match<TResult>(Func<TResult> onTimestampDescending,
        Func<TResult> onTimestampAscending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimestampDescending => onTimestampDescending(),
            _ when this == TimestampAscending => onTimestampAscending(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimestampDescending, Action onTimestampAscending, Action<string> otherwise)
    {
        if (this == TimestampDescending) onTimestampDescending();
        else if (this == TimestampAscending) onTimestampAscending();
        else otherwise(Value);
    }
}
