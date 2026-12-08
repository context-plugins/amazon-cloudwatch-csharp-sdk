using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status that was queried. If not specified in the request, this is ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetInstrumentationConfigurationStatusResponse>))]
public sealed class StatusGetInstrumentationConfigurationStatusResponse : OpenStringEnum<StatusGetInstrumentationConfigurationStatusResponse>
{
    private StatusGetInstrumentationConfigurationStatusResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetInstrumentationConfigurationStatusResponse Ready = new("READY");

    public static readonly StatusGetInstrumentationConfigurationStatusResponse Error = new("ERROR");

    public static readonly StatusGetInstrumentationConfigurationStatusResponse Active = new("ACTIVE");

    public static readonly StatusGetInstrumentationConfigurationStatusResponse Disabled = new("DISABLED");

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
