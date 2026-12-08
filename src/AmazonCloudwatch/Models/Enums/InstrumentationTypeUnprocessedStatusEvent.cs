using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of instrumentation configuration for the unprocessed status event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstrumentationTypeUnprocessedStatusEvent>))]
public sealed class InstrumentationTypeUnprocessedStatusEvent : OpenStringEnum<InstrumentationTypeUnprocessedStatusEvent>
{
    private InstrumentationTypeUnprocessedStatusEvent(string value) : base(value)
    {
    }

    public static readonly InstrumentationTypeUnprocessedStatusEvent Breakpoint = new("BREAKPOINT");

    public static readonly InstrumentationTypeUnprocessedStatusEvent Probe = new("PROBE");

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
