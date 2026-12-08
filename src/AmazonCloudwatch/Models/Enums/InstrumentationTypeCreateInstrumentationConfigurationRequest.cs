using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Type of instrumentation: BREAKPOINT (temporary) or PROBE (permanent)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeCreateInstrumentationConfigurationRequest>))]
public sealed class InstrumentationTypeCreateInstrumentationConfigurationRequest : OpenStringEnum<InstrumentationTypeCreateInstrumentationConfigurationRequest>
{
    private InstrumentationTypeCreateInstrumentationConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeCreateInstrumentationConfigurationRequest Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeCreateInstrumentationConfigurationRequest Probe = new("PROBE");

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
