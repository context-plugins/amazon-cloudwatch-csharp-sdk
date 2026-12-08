using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Type of instrumentation configuration (BREAKPOINT or PROBE). Required to identify the configuration to retrieve.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeVariantDgqviu>))]
public sealed class InstrumentationTypeVariantDgqviu : OpenStringEnum<InstrumentationTypeVariantDgqviu>
{
    private InstrumentationTypeVariantDgqviu(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeVariantDgqviu Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeVariantDgqviu Probe = new("PROBE");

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
