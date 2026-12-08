using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The log filter of the observation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogFilter>))]
public sealed class LogFilter : OpenStringEnum<LogFilter>
{
    private LogFilter(string value) : base(value)
    {
    }

    public static readonly LogFilter Error = new("ERROR");

    public static readonly LogFilter Warn = new("WARN");

    public static readonly LogFilter Info = new("INFO");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onWarn,
        Func<TResult> onInfo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == Warn => onWarn(),
            _ when this == Info => onInfo(),
            _ => otherwise(Value)
        };

    public void Match(Action onError, Action onWarn, Action onInfo, Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == Warn) onWarn();
        else if (this == Info) onInfo();
        else otherwise(Value);
    }
}
