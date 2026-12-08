using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDashboards>))]
public sealed class XAmzTargetListDashboards : OpenStringEnum<XAmzTargetListDashboards>
{
    private XAmzTargetListDashboards(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDashboards GraniteServiceVersion20100801ListDashboards = new(
        "GraniteServiceVersion20100801.ListDashboards");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListDashboards,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801ListDashboards => onGraniteServiceVersion20100801ListDashboards(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListDashboards, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801ListDashboards) onGraniteServiceVersion20100801ListDashboards();
        else otherwise(Value);
    }
}
