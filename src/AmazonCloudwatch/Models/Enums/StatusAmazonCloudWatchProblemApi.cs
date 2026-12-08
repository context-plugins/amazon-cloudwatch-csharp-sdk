using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the problem.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchProblemApi>))]
public sealed class StatusAmazonCloudWatchProblemApi : OpenStringEnum<StatusAmazonCloudWatchProblemApi>
{
    private StatusAmazonCloudWatchProblemApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchProblemApi Ignore = new("IGNORE");

    public static readonly StatusAmazonCloudWatchProblemApi Resolved = new("RESOLVED");

    public static readonly StatusAmazonCloudWatchProblemApi Pending = new("PENDING");

    public static readonly StatusAmazonCloudWatchProblemApi Recurring = new("RECURRING");

    public static readonly StatusAmazonCloudWatchProblemApi Recovering = new("RECOVERING");

    public TResult Match<TResult>(Func<TResult> onIgnore,
        Func<TResult> onResolved,
        Func<TResult> onPending,
        Func<TResult> onRecurring,
        Func<TResult> onRecovering,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignore => onIgnore(),
            _ when this == Resolved => onResolved(),
            _ when this == Pending => onPending(),
            _ when this == Recurring => onRecurring(),
            _ when this == Recovering => onRecovering(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnore,
        Action onResolved,
        Action onPending,
        Action onRecurring,
        Action onRecovering,
        Action<string> otherwise)
    {
        if (this == Ignore) onIgnore();
        else if (this == Resolved) onResolved();
        else if (this == Pending) onPending();
        else if (this == Recurring) onRecurring();
        else if (this == Recovering) onRecovering();
        else otherwise(Value);
    }
}
