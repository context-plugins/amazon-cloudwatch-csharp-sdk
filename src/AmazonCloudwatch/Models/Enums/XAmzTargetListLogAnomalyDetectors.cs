using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLogAnomalyDetectors>))]
public sealed class XAmzTargetListLogAnomalyDetectors : OpenStringEnum<XAmzTargetListLogAnomalyDetectors>
{
    private XAmzTargetListLogAnomalyDetectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLogAnomalyDetectors Logs20140328ListLogAnomalyDetectors = new(
        "Logs_20140328.ListLogAnomalyDetectors");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListLogAnomalyDetectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListLogAnomalyDetectors => onLogs20140328ListLogAnomalyDetectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListLogAnomalyDetectors, Action<string> otherwise)
    {
        if (this == Logs20140328ListLogAnomalyDetectors) onLogs20140328ListLogAnomalyDetectors();
        else otherwise(Value);
    }
}
