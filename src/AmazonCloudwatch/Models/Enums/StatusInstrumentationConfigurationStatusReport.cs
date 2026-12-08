using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the instrumentation configuration: READY, ERROR, ACTIVE, or DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstrumentationConfigurationStatusReport>))]
public sealed class StatusInstrumentationConfigurationStatusReport : OpenStringEnum<StatusInstrumentationConfigurationStatusReport>
{
    private StatusInstrumentationConfigurationStatusReport(string value) : base(value)
    {
    }

    public static readonly StatusInstrumentationConfigurationStatusReport Ready = new("READY");

    public static readonly StatusInstrumentationConfigurationStatusReport Error = new("ERROR");

    public static readonly StatusInstrumentationConfigurationStatusReport Active = new("ACTIVE");

    public static readonly StatusInstrumentationConfigurationStatusReport Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onError,
        Func<TResult> onActive,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Error => onError(),
            _ when this == Active => onActive(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onError, Action onActive, Action onDisabled, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Error) onError();
        else if (this == Active) onActive();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
