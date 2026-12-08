using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTransformer>))]
public sealed class XAmzTargetGetTransformer : OpenStringEnum<XAmzTargetGetTransformer>
{
    private XAmzTargetGetTransformer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTransformer Logs20140328GetTransformer = new("Logs_20140328.GetTransformer");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetTransformer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetTransformer => onLogs20140328GetTransformer(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetTransformer, Action<string> otherwise)
    {
        if (this == Logs20140328GetTransformer) onLogs20140328GetTransformer();
        else otherwise(Value);
    }
}
