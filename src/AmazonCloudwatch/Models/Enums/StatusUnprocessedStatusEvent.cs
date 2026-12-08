using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status that failed to be processed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUnprocessedStatusEvent>))]
public sealed class StatusUnprocessedStatusEvent : OpenStringEnum<StatusUnprocessedStatusEvent>
{
    private StatusUnprocessedStatusEvent(string value) : base(value)
    {
    }

    public static readonly StatusUnprocessedStatusEvent Ready = new("READY");

    public static readonly StatusUnprocessedStatusEvent Error = new("ERROR");

    public static readonly StatusUnprocessedStatusEvent Active = new("ACTIVE");

    public static readonly StatusUnprocessedStatusEvent Disabled = new("DISABLED");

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
