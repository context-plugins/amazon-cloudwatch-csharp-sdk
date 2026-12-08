using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateKmsKey>))]
public sealed class XAmzTargetAssociateKmsKey : OpenStringEnum<XAmzTargetAssociateKmsKey>
{
    private XAmzTargetAssociateKmsKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateKmsKey Logs20140328AssociateKmsKey = new("Logs_20140328.AssociateKmsKey");

    public TResult Match<TResult>(Func<TResult> onLogs20140328AssociateKmsKey, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328AssociateKmsKey => onLogs20140328AssociateKmsKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328AssociateKmsKey, Action<string> otherwise)
    {
        if (this == Logs20140328AssociateKmsKey) onLogs20140328AssociateKmsKey();
        else otherwise(Value);
    }
}
