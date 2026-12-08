using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAnomalies>))]
public sealed class XAmzTargetListAnomalies : OpenStringEnum<XAmzTargetListAnomalies>
{
    private XAmzTargetListAnomalies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAnomalies Logs20140328ListAnomalies = new("Logs_20140328.ListAnomalies");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListAnomalies, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListAnomalies => onLogs20140328ListAnomalies(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListAnomalies, Action<string> otherwise)
    {
        if (this == Logs20140328ListAnomalies) onLogs20140328ListAnomalies();
        else otherwise(Value);
    }
}
