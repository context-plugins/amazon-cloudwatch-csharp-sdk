using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Instrumentation type: BREAKPOINT or PROBE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationType>))]
public sealed class InstrumentationType : OpenStringEnum<InstrumentationType>
{
    private InstrumentationType(string value) : base(value)
    {
    }

    public static readonly InstrumentationType Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationType Probe = new("PROBE");

    public TResult Match<TResult>(Func<TResult> onBreakpoint, Func<TResult> onProbe, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Breakpoint => onBreakpoint(),
            _ when this == Probe => onProbe(),
            _ => otherwise(Value)
        };

    public void Match(Action onBreakpoint, Action onProbe, Action<string> otherwise)
    {
        if (this == Breakpoint) onBreakpoint();
        else if (this == Probe) onProbe();
        else otherwise(Value);
    }
}
