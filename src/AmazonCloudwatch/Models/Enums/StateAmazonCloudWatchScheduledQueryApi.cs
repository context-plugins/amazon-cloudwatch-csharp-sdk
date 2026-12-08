using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The initial state of the scheduled query. Valid values are ENABLED and DISABLED. Default is ENABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonCloudWatchScheduledQueryApi>))]
public sealed class StateAmazonCloudWatchScheduledQueryApi : OpenStringEnum<StateAmazonCloudWatchScheduledQueryApi>
{
    private StateAmazonCloudWatchScheduledQueryApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonCloudWatchScheduledQueryApi Enabled = new("ENABLED");

    public static readonly StateAmazonCloudWatchScheduledQueryApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
