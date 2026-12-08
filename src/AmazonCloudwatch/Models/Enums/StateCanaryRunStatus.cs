using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current state of the run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCanaryRunStatus>))]
public sealed class StateCanaryRunStatus : OpenStringEnum<StateCanaryRunStatus>
{
    private StateCanaryRunStatus(string value) : base(value)
    {
    }

    public static readonly StateCanaryRunStatus Running = new("RUNNING");

    public static readonly StateCanaryRunStatus Passed = new("PASSED");

    public static readonly StateCanaryRunStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onPassed, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
