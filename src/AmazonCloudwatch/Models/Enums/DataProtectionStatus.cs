using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Displays whether this log group has a protection policy, or whether it had one in the past. For more information, see PutDataProtectionPolicy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataProtectionStatus>))]
public sealed class DataProtectionStatus : OpenStringEnum<DataProtectionStatus>
{
    private DataProtectionStatus(string value) : base(value)
    {
    }

    public static readonly DataProtectionStatus Activated = new("ACTIVATED");

    public static readonly DataProtectionStatus Deleted = new("DELETED");

    public static readonly DataProtectionStatus Archived = new("ARCHIVED");

    public static readonly DataProtectionStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onActivated,
        Func<TResult> onDeleted,
        Func<TResult> onArchived,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activated => onActivated(),
            _ when this == Deleted => onDeleted(),
            _ when this == Archived => onArchived(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivated,
        Action onDeleted,
        Action onArchived,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Activated) onActivated();
        else if (this == Deleted) onDeleted();
        else if (this == Archived) onArchived();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
