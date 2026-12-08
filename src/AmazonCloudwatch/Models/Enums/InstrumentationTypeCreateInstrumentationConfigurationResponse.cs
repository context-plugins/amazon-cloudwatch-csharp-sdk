using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of instrumentation that was created, echoed from the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeCreateInstrumentationConfigurationResponse>))]
public sealed class InstrumentationTypeCreateInstrumentationConfigurationResponse : OpenStringEnum<InstrumentationTypeCreateInstrumentationConfigurationResponse>
{
    private InstrumentationTypeCreateInstrumentationConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeCreateInstrumentationConfigurationResponse Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeCreateInstrumentationConfigurationResponse Probe = new("PROBE");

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
