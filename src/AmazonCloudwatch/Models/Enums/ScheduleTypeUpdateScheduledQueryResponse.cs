using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The schedule type of the updated scheduled query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleTypeUpdateScheduledQueryResponse>))]
public sealed class ScheduleTypeUpdateScheduledQueryResponse : OpenStringEnum<ScheduleTypeUpdateScheduledQueryResponse>
{
    private ScheduleTypeUpdateScheduledQueryResponse(string value) : base(value)
    {
    }

    public static readonly ScheduleTypeUpdateScheduledQueryResponse CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly ScheduleTypeUpdateScheduledQueryResponse AwsManaged = new("AWS_MANAGED");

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
