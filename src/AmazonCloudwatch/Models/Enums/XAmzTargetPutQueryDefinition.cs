using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutQueryDefinition>))]
public sealed class XAmzTargetPutQueryDefinition : OpenStringEnum<XAmzTargetPutQueryDefinition>
{
    private XAmzTargetPutQueryDefinition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutQueryDefinition Logs20140328PutQueryDefinition = new(
        "Logs_20140328.PutQueryDefinition");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutQueryDefinition, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutQueryDefinition => onLogs20140328PutQueryDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutQueryDefinition, Action<string> otherwise)
    {
        if (this == Logs20140328PutQueryDefinition) onLogs20140328PutQueryDefinition();
        else otherwise(Value);
    }
}
