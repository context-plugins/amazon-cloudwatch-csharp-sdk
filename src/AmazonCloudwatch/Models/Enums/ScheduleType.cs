using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The schedule type of the scheduled query. Valid values are CUSTOMER_MANAGED and AWS_MANAGED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScheduleType>))]
public sealed class ScheduleType : OpenStringEnum<ScheduleType>
{
    private ScheduleType(string value) : base(value)
    {
    }

    public static readonly ScheduleType CustomerManaged = new("CUSTOMER_MANAGED");

    public static readonly ScheduleType AwsManaged = new("AWS_MANAGED");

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
