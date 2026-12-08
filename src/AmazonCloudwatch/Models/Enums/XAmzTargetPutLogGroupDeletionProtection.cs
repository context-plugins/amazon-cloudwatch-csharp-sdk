using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLogGroupDeletionProtection>))]
public sealed class XAmzTargetPutLogGroupDeletionProtection : OpenStringEnum<XAmzTargetPutLogGroupDeletionProtection>
{
    private XAmzTargetPutLogGroupDeletionProtection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLogGroupDeletionProtection Logs20140328PutLogGroupDeletionProtection = new(
        "Logs_20140328.PutLogGroupDeletionProtection");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutLogGroupDeletionProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutLogGroupDeletionProtection => onLogs20140328PutLogGroupDeletionProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutLogGroupDeletionProtection, Action<string> otherwise)
    {
        if (this == Logs20140328PutLogGroupDeletionProtection) onLogs20140328PutLogGroupDeletionProtection();
        else otherwise(Value);
    }
}
