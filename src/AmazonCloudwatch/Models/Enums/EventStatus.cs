using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the configuration update event. Possible values include INFO, WARN, and ERROR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventStatus>))]
public sealed class EventStatus : OpenStringEnum<EventStatus>
{
    private EventStatus(string value) : base(value)
    {
    }

    public static readonly EventStatus Info = new("INFO");

    public static readonly EventStatus Warn = new("WARN");

    public static readonly EventStatus Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onInfo,
        Func<TResult> onWarn,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Info => onInfo(),
            _ when this == Warn => onWarn(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfo, Action onWarn, Action onError, Action<string> otherwise)
    {
        if (this == Info) onInfo();
        else if (this == Warn) onWarn();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
