using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Filter scheduled queries by state. Valid values are ENABLED and DISABLED. If not specified, all scheduled queries are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateListScheduledQueriesRequest>))]
public sealed class StateListScheduledQueriesRequest : OpenStringEnum<StateListScheduledQueriesRequest>
{
    private StateListScheduledQueriesRequest(string value) : base(value)
    {
    }

    public static readonly StateListScheduledQueriesRequest Enabled = new("ENABLED");

    public static readonly StateListScheduledQueriesRequest Disabled = new("DISABLED");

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
