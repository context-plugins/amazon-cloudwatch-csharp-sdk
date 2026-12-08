using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of OTel enrichment for the account. Valid values are Running (enrichment is enabled) and Stopped (enrichment is disabled).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchOTelEnrichmentApi>))]
public sealed class StatusAmazonCloudWatchOTelEnrichmentApi : OpenStringEnum<StatusAmazonCloudWatchOTelEnrichmentApi>
{
    private StatusAmazonCloudWatchOTelEnrichmentApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchOTelEnrichmentApi Running = new("Running");

    public static readonly StatusAmazonCloudWatchOTelEnrichmentApi Stopped = new("Stopped");

    public TResult Match<TResult>(Func<TResult> onRunning, Func<TResult> onStopped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onStopped, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
