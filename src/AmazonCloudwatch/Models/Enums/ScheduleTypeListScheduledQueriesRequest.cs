using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Filter scheduled queries by schedule type. Valid values are CUSTOMER_MANAGED and AWS_MANAGED. If not specified, scheduled queries of all schedule types are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleTypeListScheduledQueriesRequest>))]
public sealed class ScheduleTypeListScheduledQueriesRequest : OpenStringEnum<ScheduleTypeListScheduledQueriesRequest>
{
    private ScheduleTypeListScheduledQueriesRequest(string value) : base(value)
    {
    }

    public static readonly ScheduleTypeListScheduledQueriesRequest CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly ScheduleTypeListScheduledQueriesRequest AwsManaged = new("AWS_MANAGED");

    public TResult Match<TResult>(Func<TResult> onCustomerManaged,
        Func<TResult> onAwsManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CustomerManaged => onCustomerManaged(),
            _ when this == AwsManaged => onAwsManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustomerManaged, Action onAwsManaged, Action<string> otherwise)
    {
        if (this == CustomerManaged) onCustomerManaged();
        else if (this == AwsManaged) onAwsManaged();
        else otherwise(Value);
    }
}
