using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutTransformer>))]
public sealed class XAmzTargetPutTransformer : OpenStringEnum<XAmzTargetPutTransformer>
{
    private XAmzTargetPutTransformer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutTransformer Logs20140328PutTransformer = new("Logs_20140328.PutTransformer");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutTransformer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutTransformer => onLogs20140328PutTransformer(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutTransformer, Action<string> otherwise)
    {
        if (this == Logs20140328PutTransformer) onLogs20140328PutTransformer();
        else otherwise(Value);
    }
}
