using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateKmsKey>))]
public sealed class XAmzTargetDisassociateKmsKey : OpenStringEnum<XAmzTargetDisassociateKmsKey>
{
    private XAmzTargetDisassociateKmsKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateKmsKey Logs20140328DisassociateKmsKey = new(
        "Logs_20140328.DisassociateKmsKey");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DisassociateKmsKey, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DisassociateKmsKey => onLogs20140328DisassociateKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DisassociateKmsKey, Action<string> otherwise)
    {
        if (this == Logs20140328DisassociateKmsKey) onLogs20140328DisassociateKmsKey();
        else otherwise(Value);
    }
}
