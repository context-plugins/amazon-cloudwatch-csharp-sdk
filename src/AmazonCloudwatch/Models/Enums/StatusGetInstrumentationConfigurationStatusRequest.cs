using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The single status to query for. If omitted, only ACTIVE status events are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetInstrumentationConfigurationStatusRequest>))]
public sealed class StatusGetInstrumentationConfigurationStatusRequest : OpenStringEnum<StatusGetInstrumentationConfigurationStatusRequest>
{
    private StatusGetInstrumentationConfigurationStatusRequest(string value) : base(value)
    {
    }

    public static readonly StatusGetInstrumentationConfigurationStatusRequest Ready = new("READY");

    public static readonly StatusGetInstrumentationConfigurationStatusRequest Error = new("ERROR");

    public static readonly StatusGetInstrumentationConfigurationStatusRequest Active = new("ACTIVE");

    public static readonly StatusGetInstrumentationConfigurationStatusRequest Disabled = new("DISABLED");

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
