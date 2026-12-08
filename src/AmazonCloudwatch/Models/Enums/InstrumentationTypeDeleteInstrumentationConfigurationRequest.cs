using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Type of instrumentation configuration (BREAKPOINT or PROBE). Required to identify the configuration to delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeDeleteInstrumentationConfigurationRequest>))]
public sealed class InstrumentationTypeDeleteInstrumentationConfigurationRequest : OpenStringEnum<InstrumentationTypeDeleteInstrumentationConfigurationRequest>
{
    private InstrumentationTypeDeleteInstrumentationConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeDeleteInstrumentationConfigurationRequest Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeDeleteInstrumentationConfigurationRequest Probe = new("PROBE");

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
