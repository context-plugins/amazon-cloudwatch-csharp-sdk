using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The order in which data points should be returned. TimestampDescending returns the newest data first and paginates when the MaxDatapoints limit is reached. TimestampAscending returns the oldest data first and paginates when the MaxDatapoints limit is reached. If you omit this parameter, the default of TimestampDescending is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanByGetMetricDataInput>))]
public sealed class ScanByGetMetricDataInput : OpenStringEnum<ScanByGetMetricDataInput>
{
    private ScanByGetMetricDataInput(string value) : base(value)
    {
    }

    public static readonly ScanByGetMetricDataInput TimestampDescending = new("TimestampDescending");

    public static readonly ScanByGetMetricDataInput TimestampAscending = new("TimestampAscending");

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
