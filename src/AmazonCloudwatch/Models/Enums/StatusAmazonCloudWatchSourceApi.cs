using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of the data source association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchSourceApi>))]
public sealed class StatusAmazonCloudWatchSourceApi : OpenStringEnum<StatusAmazonCloudWatchSourceApi>
{
    private StatusAmazonCloudWatchSourceApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchSourceApi Active = new("ACTIVE");

    public static readonly StatusAmazonCloudWatchSourceApi Unhealthy = new("UNHEALTHY");

    public static readonly StatusAmazonCloudWatchSourceApi Failed = new("FAILED");

    public static readonly StatusAmazonCloudWatchSourceApi DataSourceDeleteInProgress = new(
        "DATA_SOURCE_DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onUnhealthy,
        Func<TResult> onFailed,
        Func<TResult> onDataSourceDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Failed => onFailed(),
            _ when this == DataSourceDeleteInProgress => onDataSourceDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onUnhealthy,
        Action onFailed,
        Action onDataSourceDeleteInProgress,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Failed) onFailed();
        else if (this == DataSourceDeleteInProgress) onDataSourceDeleteInProgress();
        else otherwise(Value);
    }
}
