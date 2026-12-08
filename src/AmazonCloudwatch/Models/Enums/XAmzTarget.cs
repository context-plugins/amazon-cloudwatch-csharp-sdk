using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget Logs20140328DeleteAccountPolicy = new("Logs_20140328.DeleteAccountPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteAccountPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteAccountPolicy => onLogs20140328DeleteAccountPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteAccountPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteAccountPolicy) onLogs20140328DeleteAccountPolicy();
        else otherwise(Value);
    }
}
