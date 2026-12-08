using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRetentionPolicy>))]
public sealed class XAmzTargetDeleteRetentionPolicy : OpenStringEnum<XAmzTargetDeleteRetentionPolicy>
{
    private XAmzTargetDeleteRetentionPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRetentionPolicy Logs20140328DeleteRetentionPolicy = new(
        "Logs_20140328.DeleteRetentionPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteRetentionPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteRetentionPolicy => onLogs20140328DeleteRetentionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteRetentionPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteRetentionPolicy) onLogs20140328DeleteRetentionPolicy();
        else otherwise(Value);
    }
}
