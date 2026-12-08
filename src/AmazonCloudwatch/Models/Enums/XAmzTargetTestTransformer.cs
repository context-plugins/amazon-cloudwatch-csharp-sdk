using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTestTransformer>))]
public sealed class XAmzTargetTestTransformer : OpenStringEnum<XAmzTargetTestTransformer>
{
    private XAmzTargetTestTransformer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTestTransformer Logs20140328TestTransformer = new("Logs_20140328.TestTransformer");

    public TResult Match<TResult>(Func<TResult> onLogs20140328TestTransformer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328TestTransformer => onLogs20140328TestTransformer(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328TestTransformer, Action<string> otherwise)
    {
        if (this == Logs20140328TestTransformer) onLogs20140328TestTransformer();
        else otherwise(Value);
    }
}
