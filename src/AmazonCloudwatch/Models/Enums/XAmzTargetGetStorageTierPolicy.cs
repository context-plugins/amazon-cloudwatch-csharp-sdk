using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetStorageTierPolicy>))]
public sealed class XAmzTargetGetStorageTierPolicy : OpenStringEnum<XAmzTargetGetStorageTierPolicy>
{
    private XAmzTargetGetStorageTierPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetStorageTierPolicy Logs20140328GetStorageTierPolicy = new(
        "Logs_20140328.GetStorageTierPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetStorageTierPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetStorageTierPolicy => onLogs20140328GetStorageTierPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetStorageTierPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328GetStorageTierPolicy) onLogs20140328GetStorageTierPolicy();
        else otherwise(Value);
    }
}
