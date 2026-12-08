using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDashboard>))]
public sealed class XAmzTargetPutDashboard : OpenStringEnum<XAmzTargetPutDashboard>
{
    private XAmzTargetPutDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDashboard GraniteServiceVersion20100801PutDashboard = new(
        "GraniteServiceVersion20100801.PutDashboard");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutDashboard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801PutDashboard => onGraniteServiceVersion20100801PutDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutDashboard, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutDashboard) onGraniteServiceVersion20100801PutDashboard();
        else otherwise(Value);
    }
}
