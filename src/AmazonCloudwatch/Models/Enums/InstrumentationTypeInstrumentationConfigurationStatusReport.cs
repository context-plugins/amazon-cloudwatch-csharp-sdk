using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of instrumentation configuration being reported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeInstrumentationConfigurationStatusReport>))]
public sealed class InstrumentationTypeInstrumentationConfigurationStatusReport : OpenStringEnum<InstrumentationTypeInstrumentationConfigurationStatusReport>
{
    private InstrumentationTypeInstrumentationConfigurationStatusReport(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeInstrumentationConfigurationStatusReport Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeInstrumentationConfigurationStatusReport Probe = new("PROBE");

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
