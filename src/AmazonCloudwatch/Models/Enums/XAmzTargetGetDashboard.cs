using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDashboard>))]
public sealed class XAmzTargetGetDashboard : OpenStringEnum<XAmzTargetGetDashboard>
{
    private XAmzTargetGetDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDashboard GraniteServiceVersion20100801GetDashboard = new(
        "GraniteServiceVersion20100801.GetDashboard");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetDashboard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801GetDashboard => onGraniteServiceVersion20100801GetDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetDashboard, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetDashboard) onGraniteServiceVersion20100801GetDashboard();
        else otherwise(Value);
    }
}
