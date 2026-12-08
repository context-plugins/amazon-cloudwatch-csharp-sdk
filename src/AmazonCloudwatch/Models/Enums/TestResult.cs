using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies the status of canary script for this run. When Synthetics tries to determine the status but fails, the result is marked as UNKNOWN. For the overall status of canary run, see State.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestResult>))]
public sealed class TestResult : OpenStringEnum<TestResult>
{
    private TestResult(string value) : base(value)
    {
    }

    public static readonly TestResult Passed = new("PASSED");

    public static readonly TestResult Failed = new("FAILED");

    public static readonly TestResult Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action onUnknown, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
