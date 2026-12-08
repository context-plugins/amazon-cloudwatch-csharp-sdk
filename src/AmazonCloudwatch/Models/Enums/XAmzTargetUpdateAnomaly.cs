using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAnomaly>))]
public sealed class XAmzTargetUpdateAnomaly : OpenStringEnum<XAmzTargetUpdateAnomaly>
{
    private XAmzTargetUpdateAnomaly(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAnomaly Logs20140328UpdateAnomaly = new("Logs_20140328.UpdateAnomaly");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UpdateAnomaly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UpdateAnomaly => onLogs20140328UpdateAnomaly(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UpdateAnomaly, Action<string> otherwise)
    {
        if (this == Logs20140328UpdateAnomaly) onLogs20140328UpdateAnomaly();
        else otherwise(Value);
    }
}
