using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutStorageTierPolicy>))]
public sealed class XAmzTargetPutStorageTierPolicy : OpenStringEnum<XAmzTargetPutStorageTierPolicy>
{
    private XAmzTargetPutStorageTierPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutStorageTierPolicy Logs20140328PutStorageTierPolicy = new(
        "Logs_20140328.PutStorageTierPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutStorageTierPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutStorageTierPolicy => onLogs20140328PutStorageTierPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutStorageTierPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutStorageTierPolicy) onLogs20140328PutStorageTierPolicy();
        else otherwise(Value);
    }
}
