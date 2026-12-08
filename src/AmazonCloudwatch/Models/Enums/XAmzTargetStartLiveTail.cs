using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartLiveTail>))]
public sealed class XAmzTargetStartLiveTail : OpenStringEnum<XAmzTargetStartLiveTail>
{
    private XAmzTargetStartLiveTail(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartLiveTail Logs20140328StartLiveTail = new("Logs_20140328.StartLiveTail");

    public TResult Match<TResult>(Func<TResult> onLogs20140328StartLiveTail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328StartLiveTail => onLogs20140328StartLiveTail(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328StartLiveTail, Action<string> otherwise)
    {
        if (this == Logs20140328StartLiveTail) onLogs20140328StartLiveTail();
        else otherwise(Value);
    }
}
