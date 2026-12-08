using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the problem. Arguments can be passed for only problems that show a status of RECOVERING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus Resolved = new("RESOLVED");

    public TResult Match<TResult>(Func<TResult> onResolved, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resolved => onResolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onResolved, Action<string> otherwise)
    {
        if (this == Resolved) onResolved();
        else otherwise(Value);
    }
}
