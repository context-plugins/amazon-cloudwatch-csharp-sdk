using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDashboardsApi>))]
public sealed class XAmzTargetAmazonCloudWatchDashboardsApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDashboardsApi>
{
    private XAmzTargetAmazonCloudWatchDashboardsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDashboardsApi GraniteServiceVersion20100801DeleteDashboards = new(
        "GraniteServiceVersion20100801.DeleteDashboards");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DeleteDashboards,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DeleteDashboards => onGraniteServiceVersion20100801DeleteDashboards(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DeleteDashboards, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801DeleteDashboards) onGraniteServiceVersion20100801DeleteDashboards();
        else otherwise(Value);
    }
}
