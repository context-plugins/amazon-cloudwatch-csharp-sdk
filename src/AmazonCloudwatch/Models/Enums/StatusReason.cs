using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The reason for the status of the delivery source. A status reason of RESOURCE_DELETED indicates that the resource associated with the delivery source has been deleted. Note: This value is defined for selective log types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReason>))]
public sealed class StatusReason : OpenStringEnum<StatusReason>
{
    private StatusReason(string value) : base(value)
    {
    }

    public static readonly StatusReason ResourceDeleted = new("RESOURCE_DELETED");

    public TResult Match<TResult>(Func<TResult> onResourceDeleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceDeleted => onResourceDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceDeleted, Action<string> otherwise)
    {
        if (this == ResourceDeleted) onResourceDeleted();
        else otherwise(Value);
    }
}
